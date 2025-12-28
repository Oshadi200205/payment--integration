using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Interface
{
    public interface ICartRepository
    {
        Task<List<Cart>> GetAllAsync();
        Task<Cart?> GetByIdAsync(string id);
        Task<Cart> CreateAsync(Cart cart);
    }
}