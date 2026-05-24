using Ecommerce.BLL.Dtos;
using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface ICateogryService
    {
        
            Task<IEnumerable<GetCategoryDto>> GetAllAsync();

            Task<GetCategoryDto?> GetByIdAsync(int id);

            Task AddAsync(AddCategoryDto category);

        
            Task UpdateAsync(UpdateCategoryDto category);

            Task DeleteAsync(int id);
       
    }
}
