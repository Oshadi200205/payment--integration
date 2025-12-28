using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Order;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class OrderMapper
    {
        //Convert Entity to Dto
        public static OrderDto ToDto(this Order order)
        {
            
            return new OrderDto
            {
                Id = order.Id,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt,
                UserId = order.UserId,
                PaymentId = order.PaymentId,
                OrderItems = order.OrderItems.Select(c => c.ToDto()).ToList()
            };
        }

        //convert Dto to Entity
        public static Order ToEntity(this AddOrderDto addOrderDto)
        {
            return new Order
            {
               Id = addOrderDto.Id,
               Status = addOrderDto.Status,
               TotalAmount = addOrderDto.TotalAmount,
               CreatedAt = addOrderDto.CreatedAt
            };
        }
    }
}