using Domain;
using Microsoft.AspNetCore.Identity;
using NetEShop.Data;
using NetEShop.Models;

namespace NetEShop.Models
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<ConfigEmail> ConfigEmailRepository { get; }
        IBaseRepository<ConfigSms> ConfigSmsRepository { get; }
        IBaseRepository<AboutUs> AboutUsRepository { get; }
        IBaseRepository<Category> CategoryRepository { get; }
        IBaseRepository<CategoryDetails> CategoryDetailsRepository { get; }
        IBaseRepository<SubCategory> SubCategoryRepository { get; }
        IBaseRepository<ContactUs> ContactUsRepository { get; }
        IBaseRepository<Favorites> FavoritesRepository { get; }
        IBaseRepository<PhotoGallery> PhotoGalleryRepository { get; }
        IBaseRepository<ProductType> ProductTypeRepository { get; }
        IBaseRepository<Report> ReportRepository { get; }
        IBaseRepository<Rules> RulesRepository { get; }
        IBaseRepository<SaleAd> SaleAdRepository { get; }
        IBaseRepository<TypeOfAd> TypeOfAdRepository { get; }
        IBaseRepository<ApplicationUser> ApplicationUserRepository { get; }
        IBaseRepository<CategoryDetailsAd> CategoryDetailsAdRepository { get; }
        IBaseRepository<Payment> PaymentRepository { get; }

        Task<int> SaveAsync();
        void Dispose();
    }
}
