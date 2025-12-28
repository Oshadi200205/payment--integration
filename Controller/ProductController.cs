using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Product;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
         private readonly IProductRepository _productRepo;
 

        public ProductController(IProductRepository productRepository)
        {
            _productRepo = productRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
             if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var product = await _productRepo.GetAllAsync();
            var productDto = product.Select(s => s.ToDto());

            return Ok(productDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepo.GetById(id);

            if(product == null)
            {
                return NotFound();
            }
            return Ok(product.ToDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddProductDto addProductDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = addProductDto.ToEntity(); 
            await _productRepo.AddAsync(order);
            return CreatedAtAction(nameof(GetById),new{ id = order.Id},order.ToDto());
            
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
             if(!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var order = await _productRepo.DeletAsync(id);

            if(order == null)
            {
                return NotFound();
            }
    
            return NoContent();
            
        }
    }
}