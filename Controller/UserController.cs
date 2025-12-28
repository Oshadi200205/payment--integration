using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.User;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public UserController(IUserRepository userRepository)
        {
            _userRepo = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var user = await _userRepo.GetAllAsync();
            var userDto = user.Select(s => s.ToDto());

            return Ok(userDto);  
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromQuery] string id)
        {
           if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userRepo.GetById(id); 

            if(user == null)
            {
                return NotFound();
            }
            return Ok(user.ToDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddUserDto addUserDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = addUserDto.ToEntity(); 
            await _userRepo.AddAsync(user);
            return CreatedAtAction(nameof(GetById),new{ id = user.Id},user.ToDto());
        }
        
    }
}