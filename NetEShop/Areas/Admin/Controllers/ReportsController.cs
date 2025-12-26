using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NetEShop.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetEShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ادمین")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            int countPosts = _context.Reports.Count();
            int pageNumberCount;
            if(countPosts % 10 != 0)
            {
                pageNumberCount = (countPosts / 10) + 1;
            }
            else
            {
                pageNumberCount = countPosts / 10;
            }
            ViewData["pageNumberCount"] = pageNumberCount;
            ViewData["pageNumber"] = pageNumber;

            int skip = (pageNumber - 1) * 10;
            var data = _context.Reports
                .Include(r => r._Report_SaleAd)
                .OrderByDescending(p => p.Date)
                .Skip(skip)
                .Take(10);

            ViewData["NotChecked"] = await _context.Reports
                .Include(i => i._Report_SaleAd)
                .Where(w => w.status == false)
                .ToListAsync();

            return View(await data.ToListAsync());
        }

        // GET: Admin/Reports/Details/5
        public async Task<IActionResult> Details(int? id, string returnUrl)
        {
            if (id == null || _context.Reports == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var report = await _context.Reports
                .Include(r => r._Report_SaleAd)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        // GET: Admin/Reports/Delete/5
        public async Task<IActionResult> Delete(int? id, string returnUrl)
        {
            if (id == null || _context.Reports == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var report = await _context.Reports
                .Include(r => r._Report_SaleAd)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        // POST: Admin/Reports/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string returnUrl)
        {
            if (_context.Reports == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Reports'  is null.");
            }
            var report = await _context.Reports.FindAsync(id);
            if (report != null)
            {
                _context.Reports.Remove(report);
            }
            
            await _context.SaveChangesAsync();
            return Redirect(returnUrl);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checked(int id, string returnUrl)
        {
            if (_context.Reports == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Reports'  is null.");
            }
            var report = await _context.Reports.FindAsync(id);
            if (report != null)
            {
                report.status = true;
                _context.Reports.Update(report);
            }

            await _context.SaveChangesAsync();
            return Redirect(returnUrl);
        }

        private bool ReportExists(int id)
        {
          return (_context.Reports?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
