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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDBContext _context;

        public CategoryRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Category> AddAsync(Category category)
        {
           await _context.Categories.AddAsync(category);
           await _context.SaveChangesAsync();

           return category;
        }

        public async Task<Category> DeleteAsync(string id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);

            if(category == null)
            {
                return null;
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<List<Category>> GetAllAsync()
        {
           return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(string CategoryId)
        {
            return await _context.Categories.FindAsync(CategoryId);
        }
    }
}