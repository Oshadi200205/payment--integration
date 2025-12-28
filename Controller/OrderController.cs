using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Order;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/Order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;

        public OrderController (IOrderRepository orderRepository)
        {
            _orderRepo = orderRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]AddOrderDto addOrderDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var order = addOrderDto.ToEntity();
            await _orderRepo.AddAsync(order);
            return CreatedAtAction(nameof(GetById),new{ id = order.Id},order.ToDto());
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromQuery] string id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = await _orderRepo.GetByIdAsync(id);

            if(order == null)
            {
                return NotFound();
            }
            return Ok(order.ToDto());
            
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var order = await _orderRepo.GetAllAsync();
            var AddOrderDto = order.Select(s => s.ToDto());

            return Ok(AddOrderDto);
            
        }
    }
}