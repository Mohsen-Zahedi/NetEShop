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
    public class RulesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Rules
        public async Task<IActionResult> Index()
        {
              return _context.Rules != null ? 
                          View(await _context.Rules.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.Rules'  is null.");
        }

        // GET: Admin/Rules/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Rules == null)
            {
                return NotFound();
            }

            var rules = await _context.Rules
                .FirstOrDefaultAsync(m => m.ID == id);
            if (rules == null)
            {
                return NotFound();
            }

            return View(rules);
        }

        // GET: Admin/Rules/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Rules/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title")] Rules rules)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rules);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rules);
        }

        // GET: Admin/Rules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Rules == null)
            {
                return NotFound();
            }

            var rules = await _context.Rules.FindAsync(id);
            if (rules == null)
            {
                return NotFound();
            }
            return View(rules);
        }

        // POST: Admin/Rules/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title")] Rules rules)
        {
            if (id != rules.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rules);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RulesExists(rules.ID))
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
            return View(rules);
        }

        // GET: Admin/Rules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Rules == null)
            {
                return NotFound();
            }

            var rules = await _context.Rules
                .FirstOrDefaultAsync(m => m.ID == id);
            if (rules == null)
            {
                return NotFound();
            }

            return View(rules);
        }

        // POST: Admin/Rules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Rules == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Rules'  is null.");
            }
            var rules = await _context.Rules.FindAsync(id);
            if (rules != null)
            {
                _context.Rules.Remove(rules);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RulesExists(int id)
        {
          return (_context.Rules?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
