using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Interface
{
    public interface IOrderItemRepository
    {
        Task<OrderItem> AddAsync(OrderItem item);
        Task<OrderItem> DeleteAsync(int id);
        
    }
}