using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Cart;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class CartMapper
    {
        //converting Dto to Entity
        public static Cart ToEntity(this CreateCartDto cartDto)
        {
            return new Cart
            {
                Id = cartDto.Id,
                CreatedAt = cartDto.CreatedAt
            };
        }

        //convertion Entity to Dto
        public static CartDto ToDto(this Cart cart)
        {
            return new CartDto
            {
                Id = cart.Id,
                CreatedAt = cart.CreatedAt,
                CartItems = cart.CartItems.Select(c => c.ToCartItemDto()).ToList()
            };
        }

    }
}