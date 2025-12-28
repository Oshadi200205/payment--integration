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
    public class CartItemRepository : ICartItemRepository
    {
        private readonly ApplicationDBContext _context;

        public CartItemRepository(ApplicationDBContext context)
        {
            _context = context;
        }


        public async Task<CartItem> AddAsync(CartItem item)
        {
            await _context.CartItemsartItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return item;

        }

        public async Task<CartItem> DeletAsync(string id)
        {
            var item = await _context.CartItemsartItems.FirstOrDefaultAsync(x => x.Id == id);

            if(item == null)
            {
                return null;
            }

            _context.CartItemsartItems.Remove(item);
            await _context.SaveChangesAsync();
            return item;
        }
    }
}