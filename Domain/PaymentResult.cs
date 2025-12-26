using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string? GatewayUrl { get; set; }
        public string? ErrorCode { get; set; }
    }
}
