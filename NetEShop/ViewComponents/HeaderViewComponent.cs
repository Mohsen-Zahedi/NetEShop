using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetEShop.Models;

namespace NetEShop.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _db;
        public HeaderViewComponent(IUnitOfWork db)
        {
            _db = db;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _db.CategoryRepository.GetByListAsync();
            return View(categories);
        }
    }
}
