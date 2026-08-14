using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface IProductRepo:IGenericRepo<Product>
    {

        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);

        Task<IEnumerable<Product>> SearchByNameAsync(string query);
    }
}
