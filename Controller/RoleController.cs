using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Role;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/role")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleReop;

        public RoleController (IRoleRepository roleRepository)
        {
            _roleReop = roleRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]RoleDto roleDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var role = roleDto.ToEntity(); 
            await _roleReop.AddAsync(role);
            return Ok(role);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
           if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var role = await _roleReop.GetByIdAsync(id);

            if(role == null)
            {
                return NotFound();
            }
            return Ok(role.ToDto()); 
        }
        
    }
} 