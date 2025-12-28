using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    public class Cart
    {
        public string Id{ get; set; }
        public DateTime CreatedAt{ get; set; }

        public List<CartItem> CartItems{ get; set; } = new List<CartItem>();
    }
}