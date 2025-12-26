using Domain;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NetEShop.Models
{
    public class CategoryEditViewModel
    {
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }
        public string? ExistingIcon { get; set; }

        [Display(Name = "تصویر")]
        public IFormFile? NewIcon { get; set; }
    }
}
