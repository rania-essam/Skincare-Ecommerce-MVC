using Ecommerce.BLL.Dtos;
using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IProductService
    {
        // GET BY ID / UPDATE PRODUCT / DELETE PRODUCT  / ADD PRODUCT  / GET ALL PRODUCTS 
 
        Task<IEnumerable<GetProductDto>> GetAllAsync(int categoryId);

        Task<IEnumerable<GetProductDto>> SearchAsync(string query);
        Task<IEnumerable<GetProductDto>> GetAllAsync();
        Task<GetProductDto?> GetByIdAsync(int id);
        Task AddAsync(AddProductDto product);
        Task UpdateAsync(UpdateProductDto product);
        Task DeleteAsync(int id);

       Task SaveUserData();

    }
}
