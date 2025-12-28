using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Role;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class RoleMapper
    {
        //converting Dto to Entity
        public static Role ToEntity(this RoleDto roleDto)
        {
            return new Role
            {
                Id = roleDto.Id,
                Status = roleDto.Status
            };
        }

        //convertion Entity to Dto
        public static GetRoleDto ToDto(this Role role)
        {
            return new GetRoleDto
            {
                Id = role.Id,
                Status = role.Status
            };
        }
    }
}