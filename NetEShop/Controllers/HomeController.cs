using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetEShop.Models;
using Services;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace NetEShop.Controllers
{
    public class HomeController : Controller
    {
        public string Getsession(string key)
        {
            try
            {
                return HttpContext.Session.GetString(key);
            }
            catch
            {

                return null;
            }
        }

        public string GetDateTime()
        {
            return DateTime.Now.ToPersion() + " " + DateTime.Now.ToString("HH:mm:ss");
        }

        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _db;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactUs(ContactUsViewModel contact, string Captcha)
        {
            if (Getsession("Captcha") == null || Getsession("Captcha") != Captcha)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            ContactUs c = new ContactUs();
            c.Email = contact.Email;
            c.NameFamily = contact.NameFamily;
            c.Message = contact.Message;
            c.Title = contact.Title;
            c.status = false;
            c.Date = GetDateTime();

            await _db.ContactUsRepository.InsertAsync(c);
            int result = await _db.SaveAsync();
            if (result > 0)
            {
                TempData["Success"] = "پیام شما با موفقیت ارسال شد!";
                return RedirectToAction(nameof(ContactUs));
            }
            return View();
        }

        public async Task<IActionResult> AboutUs()
        {
            var result = (await _db.AboutUsRepository.GetByListAsync()).FirstOrDefault();
            return View(result);
        }

        public async Task<IActionResult> CategoryDetails(int idcategory, List<int> filter, int PageNumber = 1)
        {
            var category = await _db.CategoryRepository.GetByIdAsync(idcategory);
            if(category == null)
            {
                return BadRequest();
            }

            ViewData["ProductTypes"] = await _db.ProductTypeRepository.GetByListAsync();
            ViewData["Categories"] = await _db.CategoryRepository.Get(null, null, i => i._Category_SaleAds);
            ViewData["Category"] = category;
            ViewData["Filter"] = filter;

            Expression<Func<SaleAd, bool>> baseFilter;

            if (filter != null && filter.Any())
            {
                baseFilter = x => x.CategotyId == idcategory && x.Status == true && filter.Contains(x.ProductTypeId);
            }
            else
            {
                baseFilter = x => x.CategotyId == idcategory && x.Status == true;
            }

            //pagination
            int countPosts = await _db.SaleAdRepository.CountAsync(filter: baseFilter);
            int pageNumberCount = (int)Math.Ceiling(countPosts / (double)20);
            ViewData["pageNumberCount"] = pageNumberCount;
            ViewData["pageNumber"] = PageNumber;

            int skip = (PageNumber - 1) * 20;

            var ads = await _db.SaleAdRepository.GetFilteredByLimitAsync(
                skip,
                20,
                filter: baseFilter,
                null,
                i => i._SaleAd_Categories,
                i => i._SaleAd_PhotoGalleries,
                i => i._SaleAd_ProductType
            );

            return View(ads);
        }

        public async Task<IActionResult> AdSingel(int id)
        {
            var result = (await _db.SaleAdRepository.Get(
                filter: ad => ad.ID == id,
                null,
                a => a._SaleAd_Categories,
                a => a._SaleAd_CategoryDetailsAd,
                a => a._SaleAd_PhotoGalleries,
                a => a._SaleAd_TypeOfAd,
                a => a._SaleAd_ProductType
            )).FirstOrDefault();

            if (result == null || result.Status == false)
            {
                return NotFound();
            }

            ViewData["sender"] = await _db.ApplicationUserRepository.GetByIdAsync(result.UserId);
            var categoryDetailsAds = result._SaleAd_CategoryDetailsAd.Select(x => x.IDCategoryDetails).ToList();
            ViewData["categorydetails"] = await _db.CategoryDetailsRepository.Get(filter: cd => categoryDetailsAds.Contains(cd.ID), null);

            return View(result);
        }

        public async Task<IActionResult> Search(int id, string text, int PageNumber = 1)
        {
            if (string.IsNullOrEmpty(text) && id == 0)
            {
                return BadRequest();
            }
            ViewData["test"] = text;
            ViewData["id"] = id;

            Expression<Func<SaleAd, bool>> baseFilter;

            if (id > 0 && text == null)
            {
                baseFilter = x => x.CategotyId == id && x.Status == true;
            }
            else if (text != null && id == 0)
            {
                baseFilter = x => x.Title.Contains(text) && x.Status == true;
            }
            else
            {
                baseFilter = x => x.CategotyId == id && x.Title.Contains(text) && x.Status == true;
            }

            //pagination
            int countPosts = await _db.SaleAdRepository.CountAsync(filter: baseFilter);
            int pageNumberCount = (int)Math.Ceiling(countPosts / (double)20);
            ViewData["pageNumberCount"] = pageNumberCount;
            ViewData["pageNumber"] = PageNumber;
            int skip = (PageNumber - 1) * 20;

            var searchResult = await _db.SaleAdRepository.GetFilteredByLimitAsync(
                skip,
                20,
                filter: baseFilter,
                null,
                i => i._SaleAd_Categories,
                i => i._SaleAd_PhotoGalleries,
                i => i._SaleAd_ProductType
            );

            return View(searchResult);

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
