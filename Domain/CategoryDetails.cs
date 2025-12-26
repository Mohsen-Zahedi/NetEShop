using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class CategoryDetails
    {
        [Key]
        public int ID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [ValidateNever]
        public virtual Category _CategoryDetails_Categories { get; set; }
        public virtual ICollection<CategoryDetailsAd> _CategoryDetails_CategoryDetailsAd { get; set; } = new List<CategoryDetailsAd>();
    }
}
