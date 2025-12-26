using System.ComponentModel.DataAnnotations;

namespace NetEShop.Models
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [MaxLength(256)]
        [Display(Name = "نام و نام خانوادگی")]
        public string NameFamily { get; set; }

        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [MaxLength(11)]
        [Display(Name = "موبایل")]
        public string Mobile { get; set; }

        [MaxLength(256)]
        [Display(Name = "آدرس")]
        public string Address { get; set; }

        [MaxLength(10)]
        [Display(Name = "کدپستی")]
        public string Postalcode { get; set; }

        [Display(Name = "فروشنده؟")]
        public bool SellerStatus { get; set; }
    }
}
