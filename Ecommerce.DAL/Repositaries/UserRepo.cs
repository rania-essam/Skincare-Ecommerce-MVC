using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class UserRepo : GenericRepo<ApplicationUser> , IUserRepo
    {

        private readonly AppDbContext _context;

        public UserRepo(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<ApplicationUser> GetUserByEmailAsync(string email)
        {
            // Email is not the primary key; use a query to find by Email
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<ApplicationUser> GetUserByIDAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);

            return user;
        }
    }
}
