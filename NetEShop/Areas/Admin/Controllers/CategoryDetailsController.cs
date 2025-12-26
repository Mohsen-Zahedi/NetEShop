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
    public class CategoryDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/CategoryDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CategoryDetails.Include(c => c._CategoryDetails_Categories);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Admin/CategoryDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CategoryDetails == null)
            {
                return NotFound();
            }

            var categoryDetails = await _context.CategoryDetails
                .Include(c => c._CategoryDetails_Categories)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (categoryDetails == null)
            {
                return NotFound();
            }

            return View(categoryDetails);
        }

        // GET: Admin/CategoryDetails/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Title");
            return View();
        }

        // POST: Admin/CategoryDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title,CategoryId")] CategoryDetails categoryDetails)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoryDetails);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Title", categoryDetails.CategoryId);
            return View(categoryDetails);
        }

        // GET: Admin/CategoryDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CategoryDetails == null)
            {
                return NotFound();
            }

            var categoryDetail = await _context.CategoryDetails.FindAsync(id);
            if (categoryDetail == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Title", categoryDetail._CategoryDetails_Categories);
            return View(categoryDetail);
        }

        // POST: Admin/CategoryDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title,CategoryId")] CategoryDetails categoryDetails)
        {
            if (id != categoryDetails.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoryDetails);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryDetailsExists(categoryDetails.ID))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Icon", categoryDetails.CategoryId);
            return View(categoryDetails);
        }

        // GET: Admin/CategoryDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CategoryDetails == null)
            {
                return NotFound();
            }

            var categoryDetails = await _context.CategoryDetails
                .Include(c => c._CategoryDetails_Categories)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (categoryDetails == null)
            {
                return NotFound();
            }

            return View(categoryDetails);
        }

        // POST: Admin/CategoryDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CategoryDetails == null)
            {
                return Problem("Entity set 'ApplicationDbContext.CategoryDetails'  is null.");
            }
            var categoryDetails = await _context.CategoryDetails.FindAsync(id);
            if (categoryDetails != null)
            {
                _context.CategoryDetails.Remove(categoryDetails);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryDetailsExists(int id)
        {
          return (_context.CategoryDetails?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
