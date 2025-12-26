using Microsoft.AspNetCore.Mvc;
using NetEShop.Models;

namespace NetEShop.ViewComponents
{
    public class CategoryListViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _db;
        public CategoryListViewComponent(IUnitOfWork db)
        {
            _db = db;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _db.CategoryRepository.Get(null,null,a => a._Category_SaleAds);
            return View(categories);
        }
    }
}
