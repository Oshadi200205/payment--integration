using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Application.DTos.Cart
{
    public class CreateCartDto
    {
        public string Id{ get; set; }
        public DateTime CreatedAt{ get; set; }
        
    }
}