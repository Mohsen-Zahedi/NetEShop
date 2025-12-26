using Domain;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NetEShop.Models
{
    public class InsertAdViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "مبلغ")]
        public long Price { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(450, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "توضیحات")]
        public string Description { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "متن")]
        public string Text { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "آگهی ویژه؟")]
        public bool Special { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "برند")]
        public string Brand { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "مدل")]
        public string Model { get; set; }

        public string UserId { get; set; }
        public int premiumOption { get; set; } = 0;

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "پذیرش قوانین")]
        public bool Rules { get; set; }

        //PhotoGalleries
        public List<IFormFile>? uploadimage { get; set; }

        //Category Details
        //public List<int>? CategoryDetails { get; set; }

        //TypeOfAdId
        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "نوع آگهی")]
        public int TypeOfAdId { get; set; }

        //ProductTypeId
        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "وضعیت کالا")]
        public int ProductTypeId { get; set; }

        //CategoryID
        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        public int CategoryID { get; set; }

        //SubCategoryId
        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        public int SubCategoryId { get; set; }
    }
}
