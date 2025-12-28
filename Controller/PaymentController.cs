using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Payment;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Application.Mapper;
using Ecommerce.api.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.api.Controller
{
    [Route("api/payment")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentController (IPaymentRepository paymentRepository)
        {
            _paymentRepo = paymentRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]AddPaymentDto addPaymentDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var payment = addPaymentDto.ToEntity();
            await _paymentRepo.AddAsync(payment);
            return Ok(payment);
        }
        
        
    }
}