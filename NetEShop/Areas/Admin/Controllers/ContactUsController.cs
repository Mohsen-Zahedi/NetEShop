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
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ContactUs
        public async Task<IActionResult> Index()
        {
              return _context.ContactUs != null ? 
                          View(await _context.ContactUs.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.ContactUs'  is null.");
        }

        // GET: Admin/ContactUs/Details/5
        public async Task<IActionResult> Details(int? id, string returnUrl)
        {
            if (id == null || _context.ContactUs == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var contactUs = await _context.ContactUs
                .FirstOrDefaultAsync(m => m.ID == id);
            if (contactUs == null)
            {
                return NotFound();
            }

            return View(contactUs);
        }

        // GET: Admin/ContactUs/Delete/5
        public async Task<IActionResult> Delete(int? id, string returnUrl)
        {
            if (id == null || _context.ContactUs == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var contactUs = await _context.ContactUs
                .FirstOrDefaultAsync(m => m.ID == id);
            if (contactUs == null)
            {
                return NotFound();
            }

            return View(contactUs);
        }

        // POST: Admin/ContactUs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string returnUrl)
        {
            if (_context.ContactUs == null)
            {
                return Problem("Entity set 'ApplicationDbContext.ContactUs'  is null.");
            }
            var contactUs = await _context.ContactUs.FindAsync(id);
            if (contactUs != null)
            {
                _context.ContactUs.Remove(contactUs);
            }
            
            await _context.SaveChangesAsync();
            return Redirect(returnUrl);
        }

        private bool ContactUsExists(int id)
        {
          return (_context.ContactUs?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
