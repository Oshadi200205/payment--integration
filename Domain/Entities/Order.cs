using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Domain.Entities
{
    public class Order
    {
        public string Id{ get; set; }
        public OrderStatus Status{ get; set; }
        public Double TotalAmount{ get; set; }
        public DateTime CreatedAt{ get; set; } = DateTime.Now;

        public string? UserId{ get; set; }
        public User? User{ get; set; }

        public string? PaymentId{ get; set; }
        public Payment? payment{ get; set; }

        public List<OrderItem> OrderItems{ get; set; } = new List<OrderItem>();
    }
}