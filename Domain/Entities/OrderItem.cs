using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    public class OrderItem
    {
        public int Id{ get; set; }
        public Double Quantity{ get; set; }
        public Double UnitPrice{ get; set; }

        public string? OrderId{ get; set; }
        public Order? Order{ get; set; }
    }
}