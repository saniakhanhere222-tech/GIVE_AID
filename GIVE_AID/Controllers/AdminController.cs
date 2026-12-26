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
        // database se baat karne wala object
        private readonly ApplicationDbContext dbContext;

        // Constructor: ASP.NET khud dbContext deta hai (dependency injection)
        public AdminController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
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
    }
}