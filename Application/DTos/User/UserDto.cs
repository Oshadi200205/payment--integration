using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Order;

namespace Ecommerce.api.Application.DTos.User
{
    public class UserDto
    {
        public string Id{ get; set; } 
        public string FullName{ get; set; } = string.Empty;
        public string Email{ get; set;} = string.Empty;
        public string PasswordHash{ get; set; } = string.Empty;
        public DateTime CreatedAt{ get; set; } = DateTime.Now;

        public string? CartId{ get; set;}
        public List<OrderDto> Orders{ get; set; }
    }
}