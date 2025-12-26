using Domain;
using NetEShop.Models;

namespace NetEShop.Service.Interface
{
    public interface IAdService
    {
        Task<SaleAd?> SaveAd(InsertAdViewModel temp, List<int> CategoryDetails);
    }
}
