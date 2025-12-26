using Domain;

namespace NetEShop.Service.Interface
{
    public interface IPaymentService
    {
        Task<PaymentResult> StartPayment(SaleAd Ad, int premiumAmount);
    }
}
