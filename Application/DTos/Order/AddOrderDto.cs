using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Application.DTos.Order
{
    public class AddOrderDto
    {
        public string Id{ get; set; }
        public OrderStatus Status{ get; set; }
        public Double TotalAmount{ get; set; }
        public DateTime CreatedAt{ get; set; } = DateTime.Now;
    }
}