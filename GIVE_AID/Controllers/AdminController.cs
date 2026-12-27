using GIVE_AID.Data;                 // ApplicationDbContext
using GIVE_AID.Models;               // AddNgoViewModel
using GIVE_AID.Models.Entities;      // Ngo model
using Microsoft.AspNetCore.Mvc;      // Controller, IActionResult
using Microsoft.EntityFrameworkCore; // AnyAsync, ToListAsync

namespace GIVE_AID.Controllers
{
    // Admin ke pages ki requests ye controller handle karta hai
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IWebHostEnvironment env;

        public AdminController(ApplicationDbContext dbContext, IWebHostEnvironment env)
        {
            this.dbContext = dbContext;
            this.env = env;
        }



        // /Admin : dashboard page
        public IActionResult Index() => View();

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
                ModelState.AddModelError("Email", "Ye email pehle se registered hai.");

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
            TempData["Success"] = "NGO add ho gayi.";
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
                ModelState.AddModelError("Email", "Ye email kisi aur NGO ki hai.");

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
                TempData["Error"] = "Ye NGO causes ya programmes se linked hai.";
                return RedirectToAction(nameof(Ngos));
            }

            dbContext.Ngos.Remove(ngo);
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "NGO delete ho gayi.";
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
                ModelState.AddModelError("Name", "Ye cause pehle se maujood hai.");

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
                ModelState.AddModelError("Name", "Ye naam kisi aur cause ka hai.");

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
                TempData["Error"] = "Ye cause NGOs, programmes ya donations se linked hai. Isay Inactive kar dein.";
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
                ModelState.AddModelError("", "Icon PNG, JPG ya WEBP ho aur 1 MB se chhota ho.");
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



    }
}