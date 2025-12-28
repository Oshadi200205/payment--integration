using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Application.DTos.CartItem
{
    public class CreateCartItemDto
    {
        public string Id{ get; set; } 
        public Double Quantity{ get; set; } 
    }
}