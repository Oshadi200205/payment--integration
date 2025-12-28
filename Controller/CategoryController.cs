using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Cart;
using Ecommerce.api.Application.DTos.Category;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController (ICategoryRepository categoryRepository)
        {
            _categoryRepo = categoryRepository;
        }
        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto createCategoryDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var category = createCategoryDto.ToEntity();
            var createCategory = await _categoryRepo.AddAsync(category);

            return CreatedAtAction(nameof(GetById),new{ id = category.Id},category.ToDto());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var category = await _categoryRepo.GetAllAsync();
            var categoryDto = category.Select(s => s.ToDto());
            return Ok(category);
        }

        [HttpGet("id:guid")]
        public async Task<IActionResult> GetById([FromQuery] string id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var category = await _categoryRepo.GetByIdAsync(id);

            if(category == null)
            {
                return NotFound();
            }
            return Ok(category.ToDto());
            
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromQuery] string id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var category = await _categoryRepo.DeleteAsync(id);

            if(category == null)
            {
                return NotFound();
            }

            return NoContent();
            
        }

    }
}           