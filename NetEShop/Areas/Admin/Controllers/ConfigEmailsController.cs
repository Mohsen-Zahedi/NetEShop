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
    public class ConfigEmailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConfigEmailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ConfigEmails
        public async Task<IActionResult> Index()
        {
              return _context.ConfigEmails != null ? 
                          View(await _context.ConfigEmails.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.ConfigEmails'  is null.");
        }

        // GET: Admin/ConfigEmails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ConfigEmails == null)
            {
                return NotFound();
            }

            var configEmail = await _context.ConfigEmails
                .FirstOrDefaultAsync(m => m.ID == id);
            if (configEmail == null)
            {
                return NotFound();
            }

            return View(configEmail);
        }

        // GET: Admin/ConfigEmails/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/ConfigEmails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Username,Port,Password,Smtp")] ConfigEmail configEmail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(configEmail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(configEmail);
        }

        // GET: Admin/ConfigEmails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.ConfigEmails == null)
            {
                return NotFound();
            }

            var configEmail = await _context.ConfigEmails.FindAsync(id);
            if (configEmail == null)
            {
                return NotFound();
            }
            return View(configEmail);
        }

        // POST: Admin/ConfigEmails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Username,Port,Password,Smtp")] ConfigEmail configEmail)
        {
            if (id != configEmail.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(configEmail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConfigEmailExists(configEmail.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(configEmail);
        }

        // GET: Admin/ConfigEmails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.ConfigEmails == null)
            {
                return NotFound();
            }

            var configEmail = await _context.ConfigEmails
                .FirstOrDefaultAsync(m => m.ID == id);
            if (configEmail == null)
            {
                return NotFound();
            }

            return View(configEmail);
        }

        // POST: Admin/ConfigEmails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.ConfigEmails == null)
            {
                return Problem("Entity set 'ApplicationDbContext.ConfigEmails'  is null.");
            }
            var configEmail = await _context.ConfigEmails.FindAsync(id);
            if (configEmail != null)
            {
                _context.ConfigEmails.Remove(configEmail);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ConfigEmailExists(int id)
        {
          return (_context.ConfigEmails?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
