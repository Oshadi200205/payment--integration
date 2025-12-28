using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Domain.Entities
{
    public class Role
    {
        public int Id{ get; set; }
        public RoleStatus Status{ get; set; }

        public List<UserRoles> UserRoles{ get; set; } = new List<UserRoles>();
    }
}