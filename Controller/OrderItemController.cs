using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.OrderItem;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/OrderItem")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemRepository _orderItemRepo;

        public OrderItemController (IOrderItemRepository orderItemRepository)
        {
            _orderItemRepo = orderItemRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]AddOrderItemDto addOrderItemDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var orderItem = addOrderItemDto.ToEntity();
            await _orderItemRepo.AddAsync(orderItem);
            return Ok(orderItem);
    
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
             if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var orderItem = await _orderItemRepo.DeleteAsync(id);

            if(orderItem == null)
            {
                return NotFound();
            }
    
            return NoContent();
        }
        
    }
}