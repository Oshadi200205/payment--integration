using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Interface
{
    public interface IUserRepository
    {
        Task<User> AddAsync(User user);
        Task<User?> GetById(string id);
        Task<List<User>> GetAllAsync();
      
        
    }
}