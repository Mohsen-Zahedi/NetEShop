using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class ConfigSms
    {
        [Key]
        public int ID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "Key")]
        public string Key { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [MaxLength(250, ErrorMessage = ErrorMessage.MaxlenghtMessage)]
        [Display(Name = "Api")]
        public string Api { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ErrorMessage.RequiredMessage)]
        [Display(Name = "فعال؟")]
        public bool status { get; set; }
    }
}
