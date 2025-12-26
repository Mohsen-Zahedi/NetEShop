using Domain;
using NetEShop.Models;
using NetEShop.Service.Interface;

namespace NetEShop.Service
{
    public class UploadImageService : IUploadImageService
    {
        private readonly IUnitOfWork _db;
        private readonly IWebHostEnvironment _hosting;
        public UploadImageService(IWebHostEnvironment hosting, IUnitOfWork db)
        {
            _hosting = hosting;
            _db = db;
        }
        public async Task UploadImagesAsync(List<IFormFile> Images, int adId)
        {
            try
            {
                var upload = Path.Combine(_hosting.WebRootPath, "Upload/Ad");
                if (!Directory.Exists(upload))
                {
                    Directory.CreateDirectory(upload);
                }

                List<PhotoGallery> gallery = new List<PhotoGallery>();
                foreach (var item in Images)
                {
                    string namefile = $"{Guid.NewGuid()}-{DateTime.UtcNow:yyyyMMddHHmmssff}{Path.GetExtension(item.FileName)}";
                    PhotoGallery pg = new PhotoGallery();
                    var file = Path.Combine(upload, namefile);
                    using (var f = new FileStream(file, FileMode.Create))
                    {
                        await item.CopyToAsync(f).ConfigureAwait(false);
                    }
                    pg.SaleAdId = adId;
                    pg.Title = namefile;
                    gallery.Add(pg);
                }
                await _db.PhotoGalleryRepository.InsertRangeAsync(gallery);
                await _db.SaveAsync();
            }
            catch
            {
                throw;
            }
        }
    }
}
