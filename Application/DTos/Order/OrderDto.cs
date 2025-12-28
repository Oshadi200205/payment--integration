using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.OrderItem;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Application.DTos.Order
{
    public class OrderDto
    {
        public string Id{ get; set; }
        public OrderStatus Status{ get; set; }
        public Double TotalAmount{ get; set; }
        public DateTime CreatedAt{ get; set; } = DateTime.Now;

        public string? UserId{ get; set; }
        public string? PaymentId{ get; set; }
     
        public List<OrderItemDto> OrderItems{ get; set; }
    }
}