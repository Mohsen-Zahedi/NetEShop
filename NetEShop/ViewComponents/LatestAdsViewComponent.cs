using Microsoft.AspNetCore.Mvc;
using NetEShop.Models;

namespace NetEShop.ViewComponents
{
    public class LatestAdsViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _db;
        public LatestAdsViewComponent(IUnitOfWork db)
        {
            _db = db;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var LatestAd = await _db.SaleAdRepository.GetFilteredByLimitAsync(10,
                filter: ads => ads.Status == true,
                orderBy: order => order.OrderByDescending(q => q.Date),
                Ads => Ads._SaleAd_PhotoGalleries,
                Ads => Ads._SaleAd_Categories);

            return View(LatestAd);
        }
    }
}
