using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.CartItem;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class CartItemMapper
    {
        //Convert Entity to Dto
        public static CartItemDto ToCartItemDto(this CartItem item)
        {
            
            return new CartItemDto
            {
                Id = item.Id,
                Quantity = item.Quantity,
                CartId = item.CartId,
                ProductId = item.ProductId
            };
        }

        //convert Dto to Entity
        public static CartItem ToEntity(this CreateCartItemDto cartItemDto)
        {
            return new CartItem
            {
               Id = cartItemDto.Id,
               Quantity = cartItemDto.Quantity
            };
        }
        
    }
}