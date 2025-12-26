using Domain;
using NetEShop.Models;
using NetEShop.Service.Interface;
using NuGet.Configuration;
using RestSharp;
using Services;
using System.Threading.Tasks;

namespace NetEShop.Service
{
    public class AdService : IAdService
    {
        private readonly IUnitOfWork _db;
        private readonly IUploadImageService _uploadImageService;
        public AdService(IUnitOfWork db, IUploadImageService uploadImageService)
        {
            _db = db;
            _uploadImageService = uploadImageService;
        }
        public string GetDateTime()
        {
            return DateTime.Now.ToPersion() + " " + DateTime.Now.ToString("HH:mm:ss");
        }
        public async Task<SaleAd?> SaveAd(InsertAdViewModel temp, List<int> CategoryDetails)
        {
            //Insert Ad
            SaleAd ad = new SaleAd()
            {
                Brand = temp.Brand,
                CategotyId = temp.CategoryID,
                Date = GetDateTime(),
                Description = temp.Description,
                Model = temp.Model,
                Price = temp.Price,
                ProductTypeId = temp.ProductTypeId,
                Special = temp.Special,
                SpecialDate = GetDateTime(),
                Status = false,
                SubCategoryId = temp.SubCategoryId,
                Text = temp.Text,
                Title = temp.Title,
                TypeOfAdId = temp.TypeOfAdId,
                UserId = temp.UserId,
                Visits = 0
            };

            await _db.SaleAdRepository.InsertAsync(ad);
            int save = await _db.SaveAsync();

            //Send sms with smsir Restful services
            //var token = new Token().GetToken("915ae58ddeff9d8266f0e58d", "ali123");
            //var mesg = new MessageSendObject()
            //{
            //    Messages = new List<string> { "آگهی شما در سایت ما ثبت گردید" }.ToArray(),
            //    MobileNumbers = new List<string> { getuser.PhoneNumber }.ToArray(),
            //    LineNumber = "50002015696326",
            //    SendDateTime = null,
            //    CanContinueInCaseOfError = true
            //};
            //MessageSendResponseObject messageSendResponseObject = new MessageSend().Send(token, mesg);

            if (CategoryDetails?.Count() > 0)
            {
                try
                {
                    List<CategoryDetailsAd> cdaList = new List<CategoryDetailsAd>();
                    foreach (var item in CategoryDetails)
                    {
                        CategoryDetailsAd cda = new CategoryDetailsAd();
                        cda.IDAd = ad.ID;
                        cda.IDCategoryDetails = item;
                        cdaList.Add(cda);
                    }
                    await _db.CategoryDetailsAdRepository.InsertRangeAsync(cdaList);
                }
                catch
                {
                    throw;
                }

            }

            if (temp.uploadimage?.Count() > 0)
            {
                await _uploadImageService.UploadImagesAsync(temp.uploadimage, ad.ID);
            }

            if (save > 0)
            {
                return ad;
            }
            else
            {
                return null;
            }
        }
    }
}
