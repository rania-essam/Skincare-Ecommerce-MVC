using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface IGenericRepo<T> where T : class 
    {

        Task<T> GetAsync(int ID);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(string ID);

        Task DeleteAsync(int ID);
       

        Task SaveChangesAsync();

    }
}
