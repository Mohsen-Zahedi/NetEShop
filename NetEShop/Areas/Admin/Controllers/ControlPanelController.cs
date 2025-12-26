using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetEShop.Data;

namespace NetEShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ادمین")]
    public class ControlPanelController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ControlPanelController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var visits = await _context.SaleAds.SumAsync(s => s.Visits);
            ViewData["visits"] = visits;
            var adCount = await _context.SaleAds.CountAsync();
            ViewData["adCount"] = adCount;
            var usersCount = await _context.Users.CountAsync();
            ViewData["usersCount"] = usersCount;
            var reportsCount = await _context.Reports.CountAsync(p => p.status == false);
            ViewData["reportsCount"] = reportsCount;

            ViewData["NotChecked"] = await _context.Reports
                .Include(i => i._Report_SaleAd)
                .Where(w => w.status == false)
                .Take(5)
                .ToListAsync();

            ViewData["Contact"] = await _context.ContactUs
                .OrderByDescending(w => w.status == false)
                .Take(5)
                .ToListAsync();


            return View();
        }
    }
}
