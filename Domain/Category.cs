using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessage = "انتخاب تصویر برای دسته ها اجباری است")]
        //[MaxLength(100, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "تصویر")]
        [ValidateNever]
        public string? Icon { get; set; }

        public virtual ICollection<SaleAd> _Category_SaleAds { get; set; } = new List<SaleAd>();
        public virtual ICollection<SubCategory> _Categories_SubCategory { get; set; } = new List<SubCategory>();
        public virtual ICollection<CategoryDetails> _Categories_CategoryDetails { get; set; } = new List<CategoryDetails>();
    }
}
