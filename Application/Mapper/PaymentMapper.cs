using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Payment;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class PaymentMapper
    {
        //Convert Entity to Dto
        public static PaymentDto ToDto(this Payment payment)
        {
            
            return new PaymentDto
            {
                Id = payment.Id,
                Amount = payment.Amount,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt
            };
        }

        //convert Dto to Entity
        public static Payment ToEntity(this AddPaymentDto addPaymentDto)
        {
            return new Payment
            {
                Id = addPaymentDto.Id,
                Amount = addPaymentDto.Amount,
                Status = addPaymentDto.Status,
                CreatedAt = addPaymentDto.CreatedAt
            };
        }
    }
}