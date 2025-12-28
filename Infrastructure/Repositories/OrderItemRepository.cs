using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Domain.Entities;
using Ecommerce.api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.api.Infrastructure.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly ApplicationDBContext _context;

        public OrderItemRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<OrderItem> AddAsync(OrderItem item)
        {
            await _context.OrderItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return item;
        }

        public async Task<OrderItem> DeleteAsync(int id)
        {
            var item = await _context.OrderItems.FirstOrDefaultAsync(x => x.Id == id);

            if(item == null)
            {
                return null;
            }

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return item;

        }
    }
}