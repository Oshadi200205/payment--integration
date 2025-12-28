using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Interface
{
    public interface IPaymentRepository
    {
        Task<Payment> AddAsync(Payment payment);
        
    }
}