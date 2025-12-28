using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Interface
{
    public interface IRoleRepository
    {
        Task<Role> AddAsync(Role role);
        Task<Role?> GetByIdAsync(int id);
        
    }
}