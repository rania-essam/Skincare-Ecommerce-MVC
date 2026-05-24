using Ecommerce.DAL.Entities;
using System;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface IUserRepo : IGenericRepo<ApplicationUser>
    {
       Task<ApplicationUser> GetUserByEmailAsync(string email);

        Task<ApplicationUser> GetUserByIDAsync(string id );
    }
}
