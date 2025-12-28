using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Application.DTos.CartItem
{
    public class CartItemDto
    {
        public string Id{ get; set; } 
        public Double Quantity{ get; set; } 

        public string? CartId{ get; set; }
    
        public int? ProductId{ get; set; }
    }
}