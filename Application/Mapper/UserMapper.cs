using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.User;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class UserMapper
    {
        public static User ToEntity(this AddUserDto addUserDto)
        {
            return new User
            {
                Id = addUserDto.Id,
                FullName = addUserDto.FullName,
                Email = addUserDto.Email,
                PasswordHash = addUserDto.PasswordHash,
                CreatedAt = addUserDto.CreatedAt
            };
        }

        //convertion Entity to Dto
        public static AddUserDto ToDto(this User user)
        {
            return new AddUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                CreatedAt = user.CreatedAt
            };
        }
    }
}