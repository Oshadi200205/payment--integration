using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.DTos.Category;
using Ecommerce.api.Domain.Entities;

namespace Ecommerce.api.Application.Mapper
{
    public static class CategoryMapper
    {
         //Convert Entity to Dto
        public static CategoryDto ToDto(this Category category)
        {
            
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        //convert Dto to Entity
        public static Category ToEntity(this CreateCategoryDto createCategoryDto)
        {
            return new Category
            {
               Id = createCategoryDto.Id,
               Name = createCategoryDto.Name
            };
        }
    }
}