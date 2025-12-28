using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    public class Category
    {
        public string Id{ get; set; }
        public string Name{ get; set; } = string.Empty;

        //one to many 
        public List<Product>Products{ get; set; } = new List<Product>();
    }
}