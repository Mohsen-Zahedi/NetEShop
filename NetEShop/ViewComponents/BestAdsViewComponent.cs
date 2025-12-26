using Microsoft.AspNetCore.Mvc;
using NetEShop.Models;

namespace NetEShop.ViewComponents
{
    public class BestAdsViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _db;
        public BestAdsViewComponent(IUnitOfWork db)
        {
            _db = db;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var BestAds = await _db.SaleAdRepository.GetFilteredByLimitAsync(10,
                filter: ads => ads.Status == true,
                null,
                i => i._SaleAd_PhotoGalleries,
                i => i._SaleAd_Categories,
                i => i._SaleAd_ProductType);

            return View(BestAds);
        }
    }
}
