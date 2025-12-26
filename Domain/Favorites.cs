using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public partial class Favorites
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }

        public int SaleAdId { get; set; }

        [ForeignKey(nameof(SaleAdId))]
        public virtual SaleAd _Favorites_SaleAdId { get; set; }
    }
}
