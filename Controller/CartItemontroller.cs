using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.CartItem;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Ecommerce.api.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/cartItem")]
    [ApiController]
    public class CartItemontroller : ControllerBase
    {
        private readonly ICartItemRepository _cartItemRepository;

        public CartItemontroller (ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateCartItemDto createCartItemDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var cartItem = createCartItemDto.ToEntity();
            await _cartItemRepository.AddAsync(cartItem);
            return Ok(cartItem);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete([FromQuery]string id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var cartItem = await _cartItemRepository.DeletAsync(id);

            if(cartItem == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        
    }
}