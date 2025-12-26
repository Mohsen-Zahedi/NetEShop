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
    public class ConfigSmsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConfigSmsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ConfigSms
        public async Task<IActionResult> Index()
        {
              return _context.ConfigSms != null ? 
                          View(await _context.ConfigSms.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.ConfigSms'  is null.");
        }

        // GET: Admin/ConfigSms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ConfigSms == null)
            {
                return NotFound();
            }

            var configSms = await _context.ConfigSms
                .FirstOrDefaultAsync(m => m.ID == id);
            if (configSms == null)
            {
                return NotFound();
            }

            return View(configSms);
        }

        // GET: Admin/ConfigSms/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/ConfigSms/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Key,Api,status")] ConfigSms configSms)
        {
            if (ModelState.IsValid)
            {
                _context.Add(configSms);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(configSms);
        }

        // GET: Admin/ConfigSms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.ConfigSms == null)
            {
                return NotFound();
            }

            var configSms = await _context.ConfigSms.FindAsync(id);
            if (configSms == null)
            {
                return NotFound();
            }
            return View(configSms);
        }

        // POST: Admin/ConfigSms/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Key,Api,status")] ConfigSms configSms)
        {
            if (id != configSms.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(configSms);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConfigSmsExists(configSms.ID))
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
            return View(configSms);
        }

        // GET: Admin/ConfigSms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.ConfigSms == null)
            {
                return NotFound();
            }

            var configSms = await _context.ConfigSms
                .FirstOrDefaultAsync(m => m.ID == id);
            if (configSms == null)
            {
                return NotFound();
            }

            return View(configSms);
        }

        // POST: Admin/ConfigSms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.ConfigSms == null)
            {
                return Problem("Entity set 'ApplicationDbContext.ConfigSms'  is null.");
            }
            var configSms = await _context.ConfigSms.FindAsync(id);
            if (configSms != null)
            {
                _context.ConfigSms.Remove(configSms);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ConfigSmsExists(int id)
        {
          return (_context.ConfigSms?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
