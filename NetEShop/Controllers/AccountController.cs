using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.CodeModifier.CodeChange;
using Microsoft.EntityFrameworkCore;
using NetEShop.Data;
using NetEShop.Models;
using NetEShop.Service;
using NetEShop.Service.Interface;
using NuGet.Common;
using RestSharp;
using Services;
using System.Threading.Tasks;

namespace NetEShop.Controllers
{
    [Authorize]
    [Authorize(Roles = "ادمین,کاربر عادی")]
    public class AccountController : Controller
    {
        string merchant = "cfa83c81-89b0-4993-9445-2c3fcd323455";
        string amount;
        string authority;
        string description = "خرید اگهی ویژه";
        string callbackurl = "https://localhost:7014/Account/VerifyPayment";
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
        public string GetDate()
        {
            return DateTime.Now.ToPersion();
        }

        public string GetDateTime()
        {
            return DateTime.Now.ToPersion() + " " + DateTime.Now.ToString("HH:mm:ss");
        }

        public string GetTime()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _db;
        private readonly IAdService _adService;
        private readonly IPaymentService _paymentService;
        public AccountController(ILogger<HomeController> logger, IUnitOfWork db, UserManager<ApplicationUser> userManager,IAdService adService, IPaymentService paymentService)
        {
            _db = db;
            _logger = logger;
            _userManager = userManager;
            _adService = adService;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Category()
        {
            var result = await _db.CategoryRepository.GetByListAsync();
            return View(result);
        }

        public async Task<IActionResult> SubCategory(int idcategory)
        {
            var result = await _db.SubCategoryRepository.Get(filter: x => x.CategoryId == idcategory,orderby: o => o.OrderBy(x => x.Title));
            return View(result);
        }

        public async Task FillViewData(Category category, SubCategory subCategory, ApplicationUser user)
        {
            ViewData["SubCategory"] = subCategory;
            ViewData["ProductCategory"] = category;
            ViewData["User"] = user;

            //AdDependencies
            var Rules = await _db.RulesRepository.GetByListAsync();
            ViewData["Rules"] = Rules;

            var TypesOfAd = await _db.TypeOfAdRepository.GetByListAsync();
            ViewData["TypesOfAd"] = TypesOfAd;

            var ProductTypes = await _db.ProductTypeRepository.GetByListAsync();
            ViewData["ProductTypes"] = ProductTypes;

            var CategoryDetails = await _db.CategoryDetailsRepository.Get(x => x.CategoryId == category.Id, null);
            ViewData["CategoryDetails"] = CategoryDetails;
        }

        public async Task<IActionResult> InsertAd(int idcatgory, int idsubcategory)
        {
            var resultcategory = await _db.CategoryRepository.GetByIdAsync(idcatgory);
            var resultsubcategory = await _db.SubCategoryRepository.GetByIdAsync(idsubcategory);
            if (resultcategory == null || resultsubcategory == null)
            {
                return NotFound();
            }

            var getuser = await _userManager.GetUserAsync(User);
            if (getuser.PhoneNumber == null || getuser.NameFamily == null)
            {
                return RedirectToAction("EditUser", "Account");
            }

            await FillViewData(resultcategory, resultsubcategory, getuser);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> InsertAd(InsertAdViewModel temp, List<int> CategoryDetails)
        {
            //Validation
            if (!ModelState.IsValid || !temp.Rules)
            {
                if (!temp.Rules)
                {
                    TempData["RulesError"] = "شما باید با قوانین موافقت کنید";
                }
                var resultcategory = await _db.CategoryRepository.GetByIdAsync(temp.CategoryID);
                var resultsubcategory = await _db.SubCategoryRepository.GetByIdAsync(temp.SubCategoryId);
                var getuser = await _userManager.GetUserAsync(User);

                await FillViewData(resultcategory, resultsubcategory, getuser);
                return View(temp);
            }

            //Create Ad
            var createdAd = await _adService.SaveAd(temp, CategoryDetails);
            
            //Start Payment
            if (temp.premiumOption > 0 && createdAd != null)
            {
                var result = await _paymentService.StartPayment(createdAd, temp.premiumOption);
                if (result.IsSuccess)
                {
                    return Redirect(result.GatewayUrl);
                }
                else
                {
                    return BadRequest("error " + result.ErrorCode);
                }
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> VerifyPayment()
        {
            try
            {
                if (HttpContext.Request.Query["Authority"] != "")
                {
                    authority = HttpContext.Request.Query["Authority"];
                }
                string url = "https://api.zarinpal.com/pg/v4/payment/verify.json?merchant_id=" +
                    merchant + "&amount="
                    + amount + "&authority="
                    + authority;

                var client = new RestClient(url);
                RestSharp.Method method = RestSharp.Method.Post;
                var request = new RestRequest("", method);

                request.AddHeader("accept", "application/json");
                request.AddHeader("content-type", "application/json");
                var response = client.ExecuteAsync(request);

                Newtonsoft.Json.Linq.JObject jodata = Newtonsoft.Json.Linq.JObject.Parse(response.Result.Content);
                string data = jodata["data"].ToString();
                string errors = jodata["errors"].ToString();

                if (data != "[]")
                {
                    string refid = jodata["data"]["ref_id"].ToString();
                    ViewBag.code = refid;

                    var q = await _db.PaymentRepository.Get(filter: x => x.Status == false && x.Authority == authority,null,null);
                    var qpay = q.FirstOrDefault();
                    if (qpay == null)
                    {
                        return View();
                    }
                    else
                    {
                        qpay.Status = true;
                        qpay.RefId = refid;
                        _db.PaymentRepository.Update(qpay);
                        await _db.SaveAsync();
                        return View();
                    }
                }
                else if (errors != "[]")
                {

                    string errorscode = jodata["errors"]["code"].ToString();
                    return BadRequest($"error code {errorscode}");

                }

                return View();
            }
            catch
            {
                return View();
            }
        }

        public async Task<IActionResult> Favorties(int id, string idu)
        {
            if (id <= 0 || idu == null)
            {
                return BadRequest();
            }

            var result = await _db.SaleAdRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            var usercheck = (await _db.FavoritesRepository.Get(filter: x => x.UserId == idu && x.SaleAdId == id, null)).Any();
            if (usercheck)
            {
                return RedirectToAction("AdSingel", "Home", new { id = id });
            }

            Favorites fa = new Favorites();
            fa.UserId = idu;
            fa.SaleAdId = id;
            await _db.FavoritesRepository.InsertAsync(fa);
            await _db.SaveAsync();

            return RedirectToAction("AdSingel", "Home", new { id = id });
        }

        public async Task<IActionResult> Report(int id)
        {
            if (id <= 0)
            {
                return NoContent();
            }

            var result = await _db.SaleAdRepository.GetByIdAsync(id);
            if (result == null)
            {
                return BadRequest();
            }

            Report re = new Report();
            re.status = false;
            re.Date = GetDate();
            re.AdID = id;
            await _db.ReportRepository.InsertAsync(re);
            await _db.SaveAsync();

            return RedirectToAction("AdSingel", "Home", new { id = id });
        }

        public async Task<IActionResult> Profile()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                ViewData["FavoritesCount"] = (await _db.FavoritesRepository.Get(filter: fav => fav.UserId == user.Id, null)).Count();
                ViewData["MyAdsCount"] = (await _db.SaleAdRepository.Get(filter: ad => ad.UserId == user.Id, null)).Count();

                var res = await _userManager.GetUserAsync(User);
                UserViewModel ut = new UserViewModel();
                ut.UserName = res.UserName;
                ut.Id = res.Id;
                ut.Address = res.Address;
                ut.Mobile = res.PhoneNumber;
                ut.SellerStatus = false;
                ut.NameFamily = res.NameFamily;
                ut.Postalcode = res.Postalcode;

                return View(ut);
            }
            else
            {
                return Unauthorized();
            }

        }

        [HttpPost]
        public async Task<IActionResult> Profile(UserViewModel userTemp)
        {
            if (userTemp.Id == null)
            {
                return BadRequest();
            }

            var res = await _userManager.FindByIdAsync(userTemp.Id);
            if (res != null)
            {
                res.Address = userTemp.Address;
                res.NameFamily = userTemp.NameFamily;
                res.PhoneNumber = userTemp.Mobile;
                res.Postalcode = userTemp.Postalcode;
                res.SellerStatus = userTemp.SellerStatus;
                await _userManager.UpdateAsync(res);
            }
            return RedirectToAction(nameof(Profile));
        }

        public async Task<IActionResult> MyAd(string id)
        {

            var result = await _db.SaleAdRepository.Get(
                filter: ad => ad.UserId == id,
                null,
                a => a._SaleAd_Categories,
                a => a._SaleAd_PhotoGalleries
            );
            var user = await _userManager.FindByIdAsync(id);

            ViewData["FavoritesCount"] = (await _db.FavoritesRepository.Get(filter: fav => fav.UserId == id, null)).Count();
            ViewData["MyAdsCount"] = result.Count();

            List<AdViewModel> temps = new List<AdViewModel>();

            //if there is no add
            if (!result.Any())
            {
                AdViewModel ad = new AdViewModel();
                ad.Userid = user.Id;
                ad.NameFamily = user.NameFamily;
                temps.Add(ad);
                return View(temps);
            }

            foreach (var item in result)
            {
                AdViewModel t = new AdViewModel();
                t.Title = item.Title;
                t.Date = item.Date;
                t.Price = item.Price;
                t.Descrtion = item.Description;
                //var pic = item._SaleAd_PhotoGalleries.FirstOrDefault().Title;
                if (item._SaleAd_PhotoGalleries.FirstOrDefault() != null)
                {
                    var pic = item._SaleAd_PhotoGalleries.FirstOrDefault();
                    t.Pic = pic.Title;
                }
                t.Category = item._SaleAd_Categories.Title;
                t.IDCategory = item._SaleAd_Categories.Id;
                t.Userid = user.Id;
                t.NameFamily = user.NameFamily;
                t.ID = item.ID;
                t.IsActive = item.Status;
                temps.Add(t);
            }

            return View(temps);
        }

        public async Task<IActionResult> MyFavorite(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            var favorites = await _db.FavoritesRepository
                .Get(filter: fav => fav.UserId == id,null,a => a._Favorites_SaleAdId);

            var favoritesAdIds = favorites.Select(f => f.SaleAdId).ToList();
            var ads = await _db.SaleAdRepository.Get(filter: ads => favoritesAdIds.Contains(ads.ID), null,
                a => a._SaleAd_Categories,
                a => a._SaleAd_PhotoGalleries
            );

            ViewData["FavoritesCount"] = favorites.Count();
            ViewData["MyAdsCount"] = (await _db.SaleAdRepository.Get(filter: ad => ad.UserId == id,null)).Count();

            List<AdViewModel> temps = new List<AdViewModel>();

            if (!favorites.Any())
            {
                AdViewModel t = new AdViewModel();
                t.Userid = user.Id;
                t.NameFamily = user.NameFamily;
                temps.Add(t);

                return View(temps);
            }

            foreach (var item in ads)
            {
                AdViewModel t = new AdViewModel();
                t.Title = item.Title;
                t.Date = item.Date;
                t.Price = item.Price;
                t.Descrtion = item.Description;
                if (item._SaleAd_PhotoGalleries.FirstOrDefault() != null)
                {
                    var pic = item._SaleAd_PhotoGalleries.FirstOrDefault();
                    t.Pic = pic.Title;
                }
                t.Category = item._SaleAd_Categories.Title;
                t.IDCategory = item._SaleAd_Categories.Id;
                t.Userid = item.UserId;
                t.NameFamily = user.NameFamily;
                t.ID = item.ID;
                temps.Add(t);

            }
            return View(temps);
        }


        public async Task<IActionResult> DeleteAd(int id, string idu)
        {
            var result = await _db.SaleAdRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                var res = await _db.CategoryDetailsAdRepository.Get(x => x.IDAd == id,null);
                _db.CategoryDetailsAdRepository.DeleteRange(res);

                await _db.SaleAdRepository.DeleteById(result);
                await _db.SaveAsync();

            }

            return RedirectToAction(nameof(MyAd), new { id = idu });
        }


        public async Task<IActionResult> DeleteFav(int idad, string idu)
        {
            var result = (await _db.FavoritesRepository.Get(filter: x => x.UserId == idu && x.SaleAdId == idad,null)).FirstOrDefault();
            if (result != null)
                _db.FavoritesRepository.Delete(result);
            await _db.SaveAsync();
            return RedirectToAction(nameof(MyFavorite), new { id = idu });
        }
    }
}
