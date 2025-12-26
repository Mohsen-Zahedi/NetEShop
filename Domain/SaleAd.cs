using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class SaleAd
    {
        [Key]
        public int ID { get; set; }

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
        [MaxLength(20, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "تاریخ ثبت")]
        public string Date { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "وضعیت")]
        public bool Status { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "تعداد بازدید")]
        public int Visits { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "آگهی ویژه")]
        public bool Special { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(20, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "تاریخ انقضا")]
        public string SpecialDate { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "برند")]
        public string Brand { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "مدل")]
        public string Model { get; set; }

        public string UserId { get; set; }


        //NavigationProperties

        //TypeOfAd
        public int TypeOfAdId { get; set; }
        [ForeignKey(nameof(TypeOfAdId))]
        public virtual TypeOfAd _SaleAd_TypeOfAd { get; set; }

        //ProductType
        public int ProductTypeId { get; set; }
        [ForeignKey(nameof(ProductTypeId))]
        public virtual ProductType _SaleAd_ProductType { get; set; }

        //Category
        public int CategotyId { get; set; }
        [ForeignKey(nameof(CategotyId))]
        public virtual Category _SaleAd_Categories { get; set; }

        //SubCategory
        public int SubCategoryId { get; set; }
        [ForeignKey(nameof(SubCategoryId))]
        public virtual SubCategory _SaleAd_SubCategories { get; set; }

        //PhotoGalleries
        public virtual ICollection<PhotoGallery> _SaleAd_PhotoGalleries { get; set; }

        //Favorites
        public virtual ICollection<Favorites> _SaleAd_Favorites { get; set; }

        //Reports
        public virtual ICollection<Report> _SaleAd_Reports { get; set; }

        //CategoryDetails
        public virtual ICollection<CategoryDetailsAd> _SaleAd_CategoryDetailsAd { get; set; }

    }
}
