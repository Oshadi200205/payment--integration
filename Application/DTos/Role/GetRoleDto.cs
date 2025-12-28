using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Enums;

namespace Ecommerce.api.Application.DTos.Role
{
    public class GetRoleDto
    {
        public int Id{ get; set; }
        public RoleStatus Status{ get; set; }
    }
}