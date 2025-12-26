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
    public class SaleAdsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SaleAdsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int PageNumber = 1)
        {
            int countPosts = _context.SaleAds.Count();
            int pageNumberCount;
            if (countPosts % 20 != 0)
            {
                pageNumberCount = (countPosts / 20) + 1;
            }
            else
            {
                pageNumberCount = countPosts / 20;
            }
            ViewData["pageNumberCount"] = pageNumberCount;
            ViewData["pageNumber"] = PageNumber;

            int skip = (PageNumber - 1) * 20;
            var data = _context.SaleAds
                .Include(r => r._SaleAd_PhotoGalleries)
                .Where(w => w.Status == false)
                .OrderByDescending(p => p.Date)
                .Skip(skip)
                .Take(20);

            return View(await data.ToListAsync());
        }

        public async Task<IActionResult> Archive(int PageNumber = 1)
        {
            int countPosts = _context.SaleAds.Count();
            int pageNumberCount;
            if (countPosts % 20 != 0)
            {
                pageNumberCount = (countPosts / 20) + 1;
            }
            else
            {
                pageNumberCount = countPosts / 20;
            }
            ViewData["pageNumberCount"] = pageNumberCount;
            ViewData["pageNumber"] = PageNumber;

            int skip = (PageNumber - 1) * 20;
            var data = _context.SaleAds
                .Include(r => r._SaleAd_PhotoGalleries)
                .OrderByDescending(p => p.Date)
                .Skip(skip)
                .Take(20);

            return View(await data.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id,string returnUrl)
        {
            if (id == null || _context.SaleAds == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var saleAd = await _context.SaleAds
                .Include(r => r._SaleAd_PhotoGalleries)
                .Include(s => s._SaleAd_Categories)
                .Include(s => s._SaleAd_ProductType)
                .Include(s => s._SaleAd_SubCategories)
                .Include(s => s._SaleAd_TypeOfAd)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (saleAd == null)
            {
                return NotFound();
            }

            return View(saleAd);
        }

        public async Task<IActionResult> Delete(int? id, string returnUrl)
        {
            if (id == null || _context.SaleAds == null)
            {
                return NotFound();
            }

            ViewData["returnUrl"] = returnUrl;

            var saleAd = await _context.SaleAds
                .Include(s => s._SaleAd_Categories)
                .Include(s => s._SaleAd_ProductType)
                .Include(s => s._SaleAd_SubCategories)
                .Include(s => s._SaleAd_TypeOfAd)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (saleAd == null)
            {
                return NotFound();
            }

            return View(saleAd);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string returnUrl)
        {
            if (_context.SaleAds == null)
            {
                return Problem("Entity set 'ApplicationDbContext.SaleAds'  is null.");
            }

            var saleAd = await _context.SaleAds
                .Include(c => c._SaleAd_CategoryDetailsAd)
                .Include(p => p._SaleAd_PhotoGalleries)
                .FirstOrDefaultAsync(post => post.ID == id);

            if (saleAd != null)
            {
                var adPictures = saleAd._SaleAd_PhotoGalleries;
                if (adPictures != null)
                {
                    var Directory = Path.Combine("wwwroot", "Upload/Ad");
                    foreach (var item in adPictures)
                    {
                        var filePath = Path.Combine(Directory, item.Title);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }  
                    }
                    _context.PhotoGalleries.RemoveRange(adPictures);
                }

                var categoryDetailsAd = saleAd._SaleAd_CategoryDetailsAd;
                if (categoryDetailsAd != null)
                {
                    _context.CategoryDetailsAd.RemoveRange(categoryDetailsAd);
                }
                _context.SaleAds.Remove(saleAd);


                await _context.SaveChangesAsync();
            }

            return Redirect(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmation(int id, string returnUrl)
        {
            if (_context.SaleAds == null)
            {
                return Problem("Entity set 'ApplicationDbContext.SaleAds'  is null.");
            }
            var saleAd = await _context.SaleAds.FindAsync(id);
            if (saleAd != null)
            {
                saleAd.Status = true;
                _context.SaleAds.Update(saleAd);
                await _context.SaveChangesAsync();
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SaleAdExists(int id)
        {
          return (_context.SaleAds?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}
