using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    public class CartItem
    {
        public string Id{ get; set; } 
        public Double Quantity{ get; set; } 

        public string? CartId{ get; set; }
        public Cart? Cart{ get; set; }

        public int? ProductId{ get; set; }
        public Product? Product{ get; set; }
    }
}