using Domain;
using NetEShop.Models;
using NetEShop.Service.Interface;
using NuGet.Configuration;
using RestSharp;
using static NetEShop.Controllers.HomeController;

namespace NetEShop.Service
{
    public class PaymentService : IPaymentService
    {
        string merchant = "cfa83c81-89b0-4993-9445-2c3fcd323455";
        string amount;
        string authority;
        string description = "خرید آگهی ویژه";
        string callbackurl = "https://localhost:7014/Account/VerifyPayment";

        private readonly IUnitOfWork _db;
        public PaymentService(IUnitOfWork db)
        {
            _db = db;
        }

        public async Task<PaymentResult> StartPayment(SaleAd Ad, int premiumAmount)
        {
            amount = premiumAmount.ToString();
            //string[] metadata = new string[2];
            //metadata[0] = "";
            //metadata[1] = "";
            string requesturl;
            requesturl = "https://api.zarinpal.com/pg/v4/payment/request.json?merchant_id=" +
                merchant + "&amount=" + amount +
                "&callback_url=" + callbackurl +
                "&description=" + description;

            var client = new RestClient(requesturl);
            Method method = Method.Post;
            var request = new RestRequest("", method);

            request.AddHeader("accept", "application/json");

            request.AddHeader("content-type", "application/json");

            var requestresponse = client.ExecuteAsync(request);

            Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(requestresponse.Result.Content);
            string errorscode = jo["errors"].ToString();
            string dataauth = jo["data"].ToString();


            if (dataauth != "[]")
            {
                authority = jo["data"]["authority"].ToString();
                string gatewayUrl = "https://www.zarinpal.com/pg/StartPay/" + authority;

                try
                {
                    Payment pay = new Payment();
                    pay.AdId = Ad.ID;
                    pay.Status = false;
                    pay.Authority = authority;
                    pay.Price = amount;
                    pay.RefId = "";
                    pay.UserId = Ad.UserId;
                    await _db.PaymentRepository.InsertAsync(pay);
                    await _db.SaveAsync();
                }
                catch
                {
                    throw;
                }
                //return Redirect(gatewayUrl);
                PaymentResult result = new PaymentResult()
                {
                    IsSuccess = true,
                    GatewayUrl = gatewayUrl,
                    ErrorCode = errorscode,
                };
                return result;
            }
            else
            {
                PaymentResult failResult = new PaymentResult()
                {
                    IsSuccess = false,
                    GatewayUrl = null,
                    ErrorCode = errorscode,
                };
                //return BadRequest("error " + errorscode);
                return failResult;
            }
        }
    }
}
