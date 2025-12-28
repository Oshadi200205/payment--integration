using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Product;

namespace Ecommerce.api.Application.DTos.Category
{
    public class CategoryDto
    {
        public string Id{ get; set; }
        public string Name{ get; set; } 
        public List<ProductDto>Products{ get; set; } 
    }
}