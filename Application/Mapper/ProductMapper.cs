using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Product;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class ProductMapper
    {
         //Convert Entity to Dto
        public static ProductDto ToDto(this Product product)
        {
            
            return new ProductDto
            {
               Id = product.Id,
               Name = product.Name,
               Price = product.Price,
               StockQuantity = product.StockQuantity,
               IsActive = product.IsActive,
               CategoryId = product.CategoryId,
               CartItems = product.CartItems.Select(s => s.ToCartItemDto()).ToList()
            };
        }
        //convert Dto to Entity
        public static Product ToEntity(this AddProductDto addProductDto)
        {
            return new Product
            {
              Id = addProductDto.Id,
              Name = addProductDto.Name,
              Price = addProductDto.Price,
              StockQuantity = addProductDto.StockQuantity,
              IsActive = addProductDto.IsActive
            };
        }
        
    }
}