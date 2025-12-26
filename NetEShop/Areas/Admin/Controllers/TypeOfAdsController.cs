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
    public class TypeOfAdsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TypeOfAdsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/TypeOfAds
        public async Task<IActionResult> Index()
        {
              return _context.TypeOfAds != null ? 
                          View(await _context.TypeOfAds.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.TypeOfAds'  is null.");
        }

        // GET: Admin/TypeOfAds/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/TypeOfAds/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title")] TypeOfAd typeOfAd)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typeOfAd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(typeOfAd);
        }

        // GET: Admin/TypeOfAds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TypeOfAds == null)
            {
                return NotFound();
            }

            var typeOfAd = await _context.TypeOfAds.FindAsync(id);
            if (typeOfAd == null)
            {
                return NotFound();
            }
            return View(typeOfAd);
        }

        // POST: Admin/TypeOfAds/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title")] TypeOfAd typeOfAd)
        {
            if (id != typeOfAd.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typeOfAd);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypeOfAdExists(typeOfAd.ID))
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
            return View(typeOfAd);
        }

        // GET: Admin/TypeOfAds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TypeOfAds == null)
            {
                return NotFound();
            }

            var typeOfAd = await _context.TypeOfAds
                .FirstOrDefaultAsync(m => m.ID == id);
            if (typeOfAd == null)
            {
                return NotFound();
            }

            return View(typeOfAd);
        }

        // POST: Admin/TypeOfAds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.TypeOfAds == null)
            {
                return Problem("Entity set 'ApplicationDbContext.TypeOfAds'  is null.");
            }
            var typeOfAd = await _context.TypeOfAds.FindAsync(id);
            if (typeOfAd != null)
            {
                _context.TypeOfAds.Remove(typeOfAd);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TypeOfAdExists(int id)
        {
          return (_context.TypeOfAds?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
