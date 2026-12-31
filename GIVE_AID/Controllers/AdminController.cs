using GIVE_AID.Data;                 // ApplicationDbContext
using GIVE_AID.Models;               // AddNgoViewModel
using GIVE_AID.Models.Entities;      // Ngo model
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;      // Controller, IActionResult
using Microsoft.EntityFrameworkCore; // AnyAsync, ToListAsync

namespace GIVE_AID.Controllers
{
    // Admin ke pages ki requests ye controller handle karta hai
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IWebHostEnvironment env;

        public AdminController(ApplicationDbContext dbContext, IWebHostEnvironment env)
        {
            this.dbContext = dbContext;
            this.env = env;
        }



        // ==================== DASHBOARD ====================
        public async Task<IActionResult> Index()
        {
            // Only completed donations are counted
            var success = await dbContext.Donations
                .Include(d => d.User).Include(d => d.Cause)
                .Where(d => d.PaymentStatus == PaymentStatus.Success)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                Members = await dbContext.Users.CountAsync(u => u.Role == Roles.User),
                Ngos = await dbContext.Ngos.CountAsync(),
                ActiveProgrammes = await dbContext.Programmes.CountAsync(p => p.IsActive),
                TotalDonations = success.Sum(d => d.Amount),
                LatestDonors = success.Take(5).ToList()
            };

            // Last 6 months, oldest first
            for (var i = 5; i >= 0; i--)
            {
                var month = DateTime.Now.AddMonths(-i);
                model.Months.Add(month.ToString("MMM"));
                model.MonthTotals.Add(success
                    .Where(d => d.CreatedAt.ToLocalTime().Year == month.Year && d.CreatedAt.ToLocalTime().Month == month.Month)
                    .Sum(d => d.Amount));
            }

            // Top 4 causes, the rest become "Others"
            var causes = success.GroupBy(d => d.Cause!.Name)
                .Select(g => new { Name = g.Key, Total = g.Sum(d => d.Amount) })
                .OrderByDescending(x => x.Total).ToList();
            foreach (var c in causes.Take(4)) { model.CauseNames.Add(c.Name); model.CauseTotals.Add(c.Total); }
            if (causes.Count > 4) { model.CauseNames.Add("Others"); model.CauseTotals.Add(causes.Skip(4).Sum(x => x.Total)); }

            // Recent activities from donations, new users and programme requests
            var users = await dbContext.Users.Where(u => u.Role == Roles.User)
                .OrderByDescending(u => u.CreatedAt).Take(5).ToListAsync();
            var requests = await dbContext.ProgrammeParticipants.Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt).Take(5).ToListAsync();

            model.Activities = success.Take(5)
                .Select(d => new ActivityItem("bi-gift-fill", $"New donation of PKR {d.Amount:N0}", d.CreatedAt))
                .Concat(users.Select(u => new ActivityItem("bi-person-plus-fill", $"New user: {u.FullName}", u.CreatedAt)))
                .Concat(requests.Select(p => new ActivityItem("bi-people-fill", $"Programme request from {p.User?.FullName}", p.CreatedAt)))
                .OrderByDescending(a => a.When).Take(5).ToList();

            return View(model);
        }
        // ========== LIST ==========

        [HttpGet]
        public async Task<IActionResult> Ngos()
        {
            return View(await GetNgos());
        }

        // ========== ADD (form popup mein hai) ==========

        [HttpPost]
        [ValidateAntiForgeryToken] // jaali form requests se bachata hai
        public async Task<IActionResult> CreateNgo(AddNgoViewModel viewModel)
        {
            // same email wali NGO pehle se to nahi?
            if (await dbContext.Ngos.AnyAsync(n => n.Email == viewModel.Email))
                ModelState.AddModelError("Email", "This email is already registered");

            // error ho to list page wapas, popup data ke saath khulega
            if (!ModelState.IsValid)
            {
                ViewBag.AddNgo = viewModel;
                return View(nameof(Ngos), await GetNgos());
            }

            // form ka data Ngo model mein copy
            var ngo = new Ngo
            {
                Name = viewModel.Name,
                Email = viewModel.Email,
                ContactNumber = viewModel.ContactNumber,
                Address = viewModel.Address,
                Description = viewModel.Description,
                IsActive = viewModel.IsActive
            };

            dbContext.Ngos.Add(ngo);
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "NGO has been added";
            return RedirectToAction(nameof(Ngos));
        }

        // ========== EDIT (form popup mein hai) ==========

        // POST: badla hua data save karta hai
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNgo(Ngo viewModel)
        {
            var ngo = await dbContext.Ngos.FindAsync(viewModel.Id);
            if (ngo == null) return NotFound();

            // ye email kisi DOOSRI NGO ki to nahi?
            if (await dbContext.Ngos.AnyAsync(n => n.Email == viewModel.Email && n.Id != viewModel.Id))
                ModelState.AddModelError("Email", "This email is already registered with another Ngo.");

            // error ho to message ke saath list page par wapas
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Ngos));
            }

            // purane record mein nayi values
            ngo.Name = viewModel.Name;
            ngo.Email = viewModel.Email;
            ngo.ContactNumber = viewModel.ContactNumber;
            ngo.Address = viewModel.Address;
            ngo.Description = viewModel.Description;
            ngo.IsActive = viewModel.IsActive;

            await dbContext.SaveChangesAsync();
            TempData["Success"] = "NGO update ho gayi.";
            return RedirectToAction(nameof(Ngos));
        }

        // ========== DELETE ==========

        // sirf POST, taake link kholne se record delete na ho
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNgo(int id)
        {
            var ngo = await dbContext.Ngos.FindAsync(id);
            if (ngo == null) return NotFound();

            // linked record ho to delete nahi hoga
            if (await dbContext.NgoCauses.AnyAsync(x => x.NgoId == id) ||
                await dbContext.Programmes.AnyAsync(p => p.NgoId == id))
            {
                TempData["Error"] = "This Ngo is linked with programmes and causes categories";
                return RedirectToAction(nameof(Ngos));
            }

            dbContext.Ngos.Remove(ngo);
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "NGO has been deleted.";
            return RedirectToAction(nameof(Ngos));
        }

        // ========== HELPER ==========

        // NGO list, nayi sab se upar
        private Task<List<Ngo>> GetNgos() =>
            dbContext.Ngos.OrderByDescending(n => n.Id).ToListAsync();


        // ========== DONATION CAUSES LIST ==========

        [HttpGet]
        public async Task<IActionResult> DonationCauses()
        {
            return View(await GetCauses());
        }

        // ========== CREATE CAUSE (Add modal) ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCause(AddCauseViewModel viewModel, IFormFile? icon)
        {
            if (await dbContext.Causes.AnyAsync(c => c.Name == viewModel.Name))
                ModelState.AddModelError("Name", "This cause already exist");

            CheckIcon(icon); // icon ka type aur size

            // error ho to page wapas, popup data ke saath khulega
            if (!ModelState.IsValid)
            {
                ViewBag.AddCause = viewModel;
                return View(nameof(DonationCauses), await GetCauses());
            }

            dbContext.Causes.Add(new Cause
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
                IsActive = viewModel.IsActive,
                IconPath = icon == null ? null : await SaveIcon(icon)
            });
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Cause add ho gayi.";
            return RedirectToAction(nameof(DonationCauses));
        }

        // ========== EDIT CAUSE (Edit modal) ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCause(Cause viewModel, IFormFile? icon)
        {
            var cause = await dbContext.Causes.FindAsync(viewModel.Id);
            if (cause == null) return NotFound();

            if (await dbContext.Causes.AnyAsync(c => c.Name == viewModel.Name && c.Id != viewModel.Id))
                ModelState.AddModelError("Name", "This name has been used with another cause.");

            CheckIcon(icon);

            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(DonationCauses));
            }

            cause.Name = viewModel.Name;
            cause.Description = viewModel.Description;
            cause.IsActive = viewModel.IsActive;

            // nayi file ho tab hi icon badlo
            if (icon != null) cause.IconPath = await SaveIcon(icon);

            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Cause update ho gayi.";
            return RedirectToAction(nameof(DonationCauses));
        }

        // ========== DELETE CAUSE ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCause(int id)
        {
            var cause = await dbContext.Causes.FindAsync(id);
            if (cause == null) return NotFound();

            // linked record ho to delete nahi hoga
            if (await dbContext.NgoCauses.AnyAsync(x => x.CauseId == id) ||
                await dbContext.Programmes.AnyAsync(p => p.CauseId == id) ||
                await dbContext.Donations.AnyAsync(d => d.CauseId == id))
            {
                TempData["Error"] = "this cause has been linked with programmes or donations.Inactive recommended";
                return RedirectToAction(nameof(DonationCauses));
            }

            dbContext.Causes.Remove(cause);
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Cause delete ho gayi.";
            return RedirectToAction(nameof(DonationCauses));
        }

        // ========== CAUSE HELPERS ==========

        private Task<List<Cause>> GetCauses() =>
            dbContext.Causes.OrderByDescending(c => c.Id).ToListAsync();

        // icon khali ho to theek, warna PNG/JPG/WEBP aur 1 MB tak
        private void CheckIcon(IFormFile? icon)
        {
            if (icon == null) return;

            var ext = Path.GetExtension(icon.FileName).ToLower();
            if (!new[] { ".png", ".jpg", ".jpeg", ".webp" }.Contains(ext) || icon.Length > 1024 * 1024)
                ModelState.AddModelError("", "Icon should be PNG, JPG or WEBP ho and less than 1mb.");
        }

        // file save karke us ka path wapas deta hai
        private async Task<string> SaveIcon(IFormFile icon)
        {
            var folder = Path.Combine(env.WebRootPath, "images", "causes");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(icon.FileName).ToLower();
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await icon.CopyToAsync(stream);

            return "/images/causes/" + fileName;
        }


        // ========== PROGRAMMES LIST ==========

        [HttpGet]
        public async Task<IActionResult> Programmes()
        {
            ViewBag.Ngos = await dbContext.Ngos.OrderBy(n => n.Name).ToListAsync();
            ViewBag.Causes = await dbContext.Causes.OrderBy(c => c.Name).ToListAsync();

            var programmes = await dbContext.Programmes
                .Include(p => p.Ngo)
                .Include(p => p.Cause)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            return View(programmes);
        }

        // ========== CREATE PROGRAMME ==========


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProgramme(
            AddProgrammeViewModel viewModel,
            IFormFile? image)
        {
            // NGO aur Cause selected records exist karte hain?
            if (!await dbContext.Ngos.AnyAsync(n => n.Id == viewModel.NgoId))
                ModelState.AddModelError("NgoId", "Please select a valid NGO.");

            if (!await dbContext.Causes.AnyAsync(c => c.Id == viewModel.CauseId))
                ModelState.AddModelError("CauseId", "Please select a valid Cause.");

            // Date validation
            if (viewModel.EndDate.HasValue &&
                viewModel.EndDate.Value < viewModel.StartDate)
            {
                ModelState.AddModelError("EndDate", "End date cannot be before start date.");
            }

            // Image validation
            CheckProgrammeImage(image);

            if (!ModelState.IsValid)
            {
                ViewBag.AddProgramme = viewModel;
                ViewBag.Ngos = await dbContext.Ngos.OrderBy(n => n.Name).ToListAsync();
                ViewBag.Causes = await dbContext.Causes.OrderBy(c => c.Name).ToListAsync();

                var programmes = await dbContext.Programmes
                    .Include(p => p.Ngo)
                    .Include(p => p.Cause)
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();

                return View(nameof(Programmes), programmes);
            }

            var programme = new Programme
            {
                NgoId = viewModel.NgoId,
                CauseId = viewModel.CauseId,
                Title = viewModel.Title,
                ShortDescription = viewModel.ShortDescription,
                Description = viewModel.Description,
                Location = viewModel.Location,
                StartDate = viewModel.StartDate,
                EndDate = viewModel.EndDate,
                IsActive = viewModel.IsActive,

                // Save uploaded image
                ImagePath = image == null ? null : await SaveProgrammeImage(image)
            };

            dbContext.Programmes.Add(programme);
            await dbContext.SaveChangesAsync();

            TempData["Success"] = "Programme has been added.";

            return RedirectToAction(nameof(Programmes));
        }



        // ========== DELETE PROGRAMME ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProgramme(int id)
        {
            var programme = await dbContext.Programmes.FindAsync(id);

            if (programme == null)
                return NotFound();

            // Check linked participants
            if (await dbContext.ProgrammeParticipants.AnyAsync(p => p.ProgrammeId == id))
            {
                TempData["Error"] = "This program is linked with participants. cannot be deleted";
                return RedirectToAction(nameof(Programmes));
            }

            dbContext.Programmes.Remove(programme);
            await dbContext.SaveChangesAsync();

            TempData["Success"] = "Programme has been deleted";

            return RedirectToAction(nameof(Programmes));
        }

        // ========== EDIT PROGRAMME ==========


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProgramme(AddProgrammeViewModel viewModel, IFormFile? image) // NEW
        {
            var programme = await dbContext.Programmes.FindAsync(viewModel.Id);
            if (programme == null) return NotFound();

            if (!await dbContext.Ngos.AnyAsync(n => n.Id == viewModel.NgoId))
                ModelState.AddModelError("NgoId", "Please select a valid NGO.");

            if (!await dbContext.Causes.AnyAsync(c => c.Id == viewModel.CauseId))
                ModelState.AddModelError("CauseId", "Please select a valid Cause.");

            if (viewModel.EndDate.HasValue && viewModel.EndDate.Value < viewModel.StartDate)
                ModelState.AddModelError("EndDate", "End date cannot be before start date.");

            CheckProgrammeImage(image); // NEW

            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Programmes));
            }

            programme.NgoId = viewModel.NgoId;
            programme.CauseId = viewModel.CauseId;
            programme.Title = viewModel.Title;
            programme.ShortDescription = viewModel.ShortDescription;
            programme.Description = viewModel.Description;
            programme.Location = viewModel.Location;
            programme.StartDate = viewModel.StartDate;
            programme.EndDate = viewModel.EndDate;
            programme.IsActive = viewModel.IsActive;

            // NEW: nayi image di ho tab hi badlo
            if (image != null) programme.ImagePath = await SaveProgrammeImage(image);

            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Programme has been updated.";
            return RedirectToAction(nameof(Programmes));
        }
        // ========== PROGRAMME IMAGE HELPERS ==========

        // Image optional hai, warna PNG/JPG/WEBP aur maximum 1 MB
        private void CheckProgrammeImage(IFormFile? image)
        {
            if (image == null) return;

            var ext = Path.GetExtension(image.FileName).ToLower();

            if (!new[] { ".png", ".jpg", ".jpeg", ".webp" }.Contains(ext)
                || image.Length > 1024 * 1024)
            {
                ModelState.AddModelError(
                    "",
                    "Programme image should be PNG, JPG or WEBP and less than 1 mb."
                );
            }
        }

        // Image save karke uska path return karta hai
        private async Task<string> SaveProgrammeImage(IFormFile image)
        {
            var folder = Path.Combine(
                env.WebRootPath,
                "images",
                "programmes"
            );

            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() +
                           Path.GetExtension(image.FileName).ToLower();

            using var stream = System.IO.File.Create(
                Path.Combine(folder, fileName)
            );

            await image.CopyToAsync(stream);

            return "/images/programmes/" + fileName;
        }

        // ========== PROGRAMME PARTICIPATION ==========
        //this section handles the participation of users in programmes, including listing participants
        [HttpGet]
        public async Task<IActionResult> ProgrammeParticipation()
        {
            ViewBag.Programmes = await dbContext.Programmes.OrderBy(p => p.Title).ToListAsync();
            ViewBag.Users = await dbContext.Users.Where(u => u.Role == Roles.User).OrderBy(u => u.FullName).ToListAsync();

            var list = await dbContext.ProgrammeParticipants
                .Include(x => x.User).Include(x => x.Programme)
                .OrderByDescending(x => x.Id).ToListAsync();
            return View(list);
        }

        //this section handles creation of new paricipants
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateParticipant(AddParticipantViewModel vm)
        {
            if (!await dbContext.Programmes.AnyAsync(p => p.Id == vm.ProgrammeId) ||
                !await dbContext.Users.AnyAsync(u => u.Id == vm.UserId))
                ModelState.AddModelError("", "Please, choose correct programme and user");

            if (await dbContext.ProgrammeParticipants.AnyAsync(x => x.ProgrammeId == vm.ProgrammeId && x.UserId == vm.UserId))
                ModelState.AddModelError("", "This user has already joined this programme");

            if (!ModelState.IsValid) return ParticipantError();

            dbContext.ProgrammeParticipants.Add(new ProgrammeParticipant
            {
                ProgrammeId = vm.ProgrammeId,
                UserId = vm.UserId,
                ContactNumber = vm.ContactNumber,
                Message = vm.Message,
                Status = vm.Status,
                AdminRemark = vm.AdminRemark
            });
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Participant has been added";
            return RedirectToAction(nameof(ProgrammeParticipation));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditParticipant(EditParticipantViewModel vm)
        {
            var item = await dbContext.ProgrammeParticipants.FindAsync(vm.Id);
            if (item == null) return NotFound();
            if (!ModelState.IsValid) return ParticipantError();

            item.ContactNumber = vm.ContactNumber;
            item.Message = vm.Message;
            item.Status = vm.Status;
            item.AdminRemark = vm.AdminRemark;
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Participant has been updated";
            return RedirectToAction(nameof(ProgrammeParticipation));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteParticipant(int id)
        {
            var item = await dbContext.ProgrammeParticipants.FindAsync(id);
            if (item == null) return NotFound();
            dbContext.ProgrammeParticipants.Remove(item);
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Participant has been deleted";
            return RedirectToAction(nameof(ProgrammeParticipation));
        }

        private IActionResult ParticipantError()
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(ProgrammeParticipation));
        }

        // ==================== DONATIONS ====================

        // FEATURE: Donation list
        [HttpGet]
        public async Task<IActionResult> Donations()
        {
            // Dropdown data for the Add Donation popup
            ViewBag.Users = await dbContext.Users
                .Where(u => u.Role == Roles.User)
                .OrderBy(u => u.FullName)
                .ToListAsync();
            ViewBag.Causes = await dbContext.Causes.OrderBy(c => c.Name).ToListAsync();

            // Table data, newest first
            var donations = await dbContext.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .OrderByDescending(d => d.Id)
                .ToListAsync();

            return View(donations);
        }

        // FEATURE: Manual donation (money already received)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDonation(DonationViewModel vm)
        {
            if (!await dbContext.Users.AnyAsync(u => u.Id == vm.UserId && u.Role == Roles.User))
                ModelState.AddModelError("", "Please select a valid donor.");

            if (!await dbContext.Causes.AnyAsync(c => c.Id == vm.CauseId))
                ModelState.AddModelError("", "Please select a valid cause.");

            // Reject values that are not part of the enum
            if (!Enum.IsDefined(vm.PaymentMethod))
                ModelState.AddModelError("", "Please select a valid payment method.");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Donations));
            }

            dbContext.Donations.Add(new Donation
            {
                UserId = vm.UserId,
                CauseId = vm.CauseId,
                Amount = vm.Amount,
                PaymentMethod = vm.PaymentMethod,
                PaymentStatus = PaymentStatus.Success,   // money is already received
                TransactionReference = "MAN-" + Guid.NewGuid().ToString("N")[..20]
            });
            await dbContext.SaveChangesAsync();

            TempData["Success"] = "Donation added successfully.";
            return RedirectToAction(nameof(Donations));
        }


        // ==================== MEMBERS MANAGEMENT ====================
        // FEATURE: List all members (normal users, not admins) 
        [HttpGet]
        public async Task<IActionResult> Members()
        {
            // Sirf normal User accounts fetch karein, Admin accounts nahi
            var members = await dbContext.Users
                .Where(u => u.Role == Roles.User)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            // Summary cards ke counts
            var viewModel = new MemberManagementViewModel
            {
                Members = members,
                TotalMembers = members.Count,
                ActiveMembers = members.Count(u => u.IsActive),
                InactiveMembers = members.Count(u => !u.IsActive)
            };

            return View(viewModel);
        }

        // Change Member Account Status --sleek toggle at admin's members management page
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMemberStatus(int id)
        {
            var member = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == Roles.User);

            if (member == null)
            {
                TempData["Error"] = "Member not found.";
                return RedirectToAction(nameof(Members));
            }

            // Active ko Inactive aur Inactive ko Active karega
            member.IsActive = !member.IsActive;

            await dbContext.SaveChangesAsync();

            TempData["Success"] = member.IsActive
                ? "Member account activated successfully."
                : "Member account deactivated successfully.";

            return RedirectToAction(nameof(Members));
        }


        // ==================== QUERY MANAGEMENT ====================
        // FEATURE: Display all received support queries

        [HttpGet]
        public async Task<IActionResult> Queries()
        {
            var queries = await dbContext.SupportQueries
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            var viewModel = new QueryManagementViewModel
            {
                Queries = queries,
                TotalQueries = queries.Count,
                OpenQueries = queries.Count(q => q.Status == QueryStatus.Open),
                RepliedQueries = queries.Count(q => q.Status == QueryStatus.Replied)
            };

            return View(viewModel);
        }

        // Reply to support query
        // FEATURE: Save admin reply and prepare email

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyQuery(int id, string reply)
        {
            if (string.IsNullOrWhiteSpace(reply))
            {
                TempData["Error"] = "Please enter a reply.";
                return RedirectToAction(nameof(Queries));
            }

            var query = await dbContext.SupportQueries
                .FirstOrDefaultAsync(q => q.Id == id);

            if (query == null)
            {
                TempData["Error"] = "Query not found.";
                return RedirectToAction(nameof(Queries));
            }

            if (query.Status == QueryStatus.Replied)
            {
                TempData["Error"] = "This query has already been replied to.";
                return RedirectToAction(nameof(Queries));
            }

            query.Reply = reply.Trim();
            query.Status = QueryStatus.Replied;
            query.RepliedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            // Prepare email details
            TempData["EmailTo"] = query.Email;
            TempData["EmailSubject"] = $"RE: GIVE-AID Support Query - {query.Subject}";

            TempData["EmailBody"] =
                $"Dear {query.Name},\n\n" +
                $"{reply.Trim()}\n\n" +
                "Regards,\nGIVE-AID Support Team";

            TempData["Success"] = "Reply saved successfully. Your email application will open.";

            return RedirectToAction(nameof(Queries));
        }






    }
}