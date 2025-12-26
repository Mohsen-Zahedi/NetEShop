using NetEShop.Models;

namespace NetEShop.Service.Interface
{
    public interface IUploadImageService
    {
        Task UploadImagesAsync(List<IFormFile> Images, int adId);
    }
}
