using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.OrderItem;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class OrderItemMapper
    {
         //Convert Entity to Dto
        public static OrderItemDto ToDto(this OrderItem orderItem)
        {
            
            return new OrderItemDto
            {
               Id = orderItem.Id,
               Quantity = orderItem.Quantity,
               UnitPrice = orderItem.UnitPrice,
               OrderId = orderItem.OrderId
            };
        }

        //convert Dto to Entity
        public static OrderItem ToEntity(this AddOrderItemDto addOrderItemDto)
        {
            return new OrderItem
            {
               Id = addOrderItemDto.Id,
               Quantity = addOrderItemDto.Quantity,
               UnitPrice = addOrderItemDto.UnitPrice,
            };
        }
    }
}