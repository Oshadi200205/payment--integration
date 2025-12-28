using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Domain.Entities
{
    public class Payment
    {
        public string Id{ get; set; }
        public double Amount{ get; set; } 
        public PaymentStatus Status{ get; set; }
        public DateTime CreatedAt{ get; set; } = DateTime.Now;
    }
}