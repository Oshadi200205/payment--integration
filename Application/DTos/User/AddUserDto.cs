using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Application.DTos.User
{
    public class AddUserDto
    {
        public string Id{ get; set; } 
        public string FullName{ get; set; } = string.Empty;
        public string Email{ get; set;} = string.Empty;
        public string PasswordHash{ get; set; } = string.Empty;
        public DateTime CreatedAt{ get; set; } = DateTime.Now;
    }
}