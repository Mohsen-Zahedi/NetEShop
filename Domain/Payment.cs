using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class Payment
    {
        [Key]
        public int ID { get; set; }
        [Display(Name = "کد پیگیری")]
        public string Authority { get; set; }
        [Display(Name = "شماره مرجع")]
        public string RefId { get; set; }
        [Display(Name = "شناسه آگهی")]
        public int AdId { get; set; }
        [Display(Name = "شناسه کاربر")]
        public string UserId { get; set; }
        [Display(Name = "مبلغ")]
        public string Price { get; set; }
        [Display(Name = "وضعیت")]
        public bool Status { get; set; }
    }
}
