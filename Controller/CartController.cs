using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Cart;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Ecommerce.api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/cart")]
    [ApiController]
    public class CartController : ControllerBase
    {      
        private readonly ICartRepository _cartRepository;

        public CartController (ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCartDto cartDto)
        {
           if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var cart = cartDto.ToEntity();
            await _cartRepository.CreateAsync(cart);

            return CreatedAtAction(nameof(GetById),new{ id = cart.Id},cart.ToDto());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var cart = await _cartRepository.GetAllAsync();
            var cartDtos = cart.Select(s => s.ToDto());

            return Ok(cartDtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromQuery] string id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var cart = await _cartRepository.GetByIdAsync(id);
            
            if(cart == null)
            {
                return NotFound();
            }
            return Ok(cart.ToDto());
            
        }
        
    }
}