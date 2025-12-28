using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.CartItem;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.DTos.Cart
{
    public class CartDto
    {
        
        public string Id{ get; set; }
        public DateTime CreatedAt{ get; set; }

        public List<CartItemDto> CartItems{ get; set; } 
    }
}