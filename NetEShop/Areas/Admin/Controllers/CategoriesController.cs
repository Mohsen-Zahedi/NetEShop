using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NetEShop.Data;
using NetEShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetEShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ادمین")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Categories
        public async Task<IActionResult> Index()
        {
              return _context.Categories != null ? 
                          View(await _context.Categories.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.Categories'  is null.");
        }

        // GET: Admin/Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Categories == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Admin/Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Icon")] Category category, IFormFile newIcon)
        {
            if (ModelState.IsValid)
            {
                var upload = Path.Combine("wwwroot", "Upload/Category");
                if (!Directory.Exists(upload))
                {
                    Directory.CreateDirectory(upload);
                }

                string namefile = $"{Guid.NewGuid()}-{DateTime.UtcNow:yyyyMMddHHmmssff}{Path.GetExtension(newIcon.FileName)}";

                var file = Path.Combine(upload, namefile);
                using (var f = new FileStream(file, FileMode.Create))
                {
                    await newIcon.CopyToAsync(f).ConfigureAwait(false);
                }

                category.Icon = namefile;
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Admin/Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Categories == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            CategoryEditViewModel editViewModel = new CategoryEditViewModel();
            editViewModel.Id = category.Id;
            editViewModel.Title = category.Title;
            if(category.Icon != null)
            {
                editViewModel.ExistingIcon = category.Icon;
            }
            

            return View(editViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            category.Title = model.Title;

            if (model.NewIcon != null)
            {
                var uploadPath = Path.Combine("wwwroot", "Upload/Category");
                Directory.CreateDirectory(uploadPath);

                string namefile = $"{Guid.NewGuid()}-{DateTime.UtcNow:yyyyMMddHHmmssff}{Path.GetExtension(model.NewIcon.FileName)}";

                var filePath = Path.Combine(uploadPath, namefile);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.NewIcon.CopyToAsync(stream);
                }

                // حذف تصویر قبلی
                if (!string.IsNullOrEmpty(category.Icon))
                {
                    var oldPath = Path.Combine(uploadPath, category.Icon);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                category.Icon = namefile;
            }

            _context.Update(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Admin/Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Categories == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Admin/Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Categories == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Categories'  is null.");
            }
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                if (!string.IsNullOrEmpty(category.Icon))
                {
                    var uploadPath = Path.Combine("wwwroot", "Upload/Category");
                    var oldPath = Path.Combine(uploadPath, category.Icon);

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                _context.Categories.Remove(category);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
          return (_context.Categories?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
