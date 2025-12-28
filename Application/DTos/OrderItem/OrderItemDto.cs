using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Application.DTos.OrderItem
{
    public class OrderItemDto
    {
        public int Id{ get; set; }
        public Double Quantity{ get; set; }
        public Double UnitPrice{ get; set; }

        public string? OrderId{ get; set; }
    }
}