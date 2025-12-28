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
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDBContext _cotext;
        public ProductRepository(ApplicationDBContext context)
        {
            _cotext = context;
        }

        public async Task<Product> AddAsync(Product product)
        {
            await _cotext.Products.AddAsync(product);
            await _cotext.SaveChangesAsync();

            return product;
        }

        public async Task<Product> DeletAsync(int id)
        {
            var product =  await _cotext.Products.FirstOrDefaultAsync(x => x.Id == id);

            if(product == null)
            {
                return null;
            }

            _cotext.Products.Remove(product);
            await _cotext.SaveChangesAsync();
            return product;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _cotext.Products.ToListAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _cotext.Products.FindAsync(id);
        }
    }
}