using Ecommerce.DAL.IRepositaries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class GenericRepo<T>:IGenericRepo<T> where T : class
    {

        //EF Core Context Instance to deal with DB
        private readonly AppDbContext _context;

        // store dbsets in a var
        private readonly DbSet<T> _dbset;

        
        public GenericRepo(AppDbContext dbContext) {
            _context = dbContext;
            _dbset = dbContext.Set<T>();  // T will be the entity type that we want to work with, and this will give us the corresponding DbSet for that entity type.


        }

        public async Task AddAsync(T entity)
        {
           await _dbset.AddAsync(entity); 
        }

        public async Task UpdateAsync(T entity)
        {
              _dbset.Update(entity);    
        }

     

        public async Task<IEnumerable<T>> GetAllAsync()
        {
           return await _dbset.ToListAsync();
        }

        public async Task<T?> GetAsync(int ID)
        {
            return await _dbset.FindAsync(ID);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string ID)
        {
            var entity = await _dbset.FindAsync(ID);

            if (entity == null)
            {
                throw new Exception($"Entity with ID {ID} not found.");
            }

            if (entity != null)
            {
                _dbset.Remove(entity);
            }
        }

        public async Task DeleteAsync(int ID)
        {
            var entity = await _dbset.FindAsync(ID);

            if (entity == null)
            {
                throw new Exception($"Entity with ID {ID} not found.");
            }

            if (entity != null)
            {
                _dbset.Remove(entity);
            }
        }

        public async Task<T?> GetAsync(
           Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>()
                .FirstOrDefaultAsync(predicate);
        }
    }
}
