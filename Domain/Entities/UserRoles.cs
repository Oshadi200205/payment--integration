using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    public class UserRoles
    {
        public string Id{ get; set;}
        public string? UserId{ get; set; }
        public User? User{ get; set; }

        public int? RoleId{ get; set; }
        public Role? Role{ get; set; }
    }
}