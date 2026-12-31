using GIVE_AID.Data;
using GIVE_AID.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GIVE_AID.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public HomeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var causes = await dbContext.Causes
                .Where(c => c.IsActive)
                .OrderBy(c => c.Id)
                .Take(6)
                .ToListAsync();

            ViewBag.Programmes = await dbContext.Programmes
          .Include(p => p.Ngo)      // NEW
          .Include(p => p.Cause)    // NEW
          .Where(p => p.IsActive)
          .OrderBy(p => p.Id)
          .Take(3)
          .ToListAsync();

            return View(causes);
        }

        public IActionResult Donate()
        {
            return View();
        }

        public IActionResult Payment()
        {
            return View();
        }

        public IActionResult HelpCentre()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult OurPartners()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}