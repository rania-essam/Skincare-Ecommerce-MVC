using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class ProductRepo : GenericRepo<Product>,IProductRepo
    {
        private readonly AppDbContext _context;
        public ProductRepo(AppDbContext context):base(context)
        {
            _context = context;
            
        }

        // get products by cateogry name 

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
     .Include(p => p.cateogry)
     .Where(p => p.CateogryId == categoryId)
     .ToListAsync();
        }


        public async Task<IEnumerable<Product>> SearchByNameAsync(string query)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(query))
                .ToListAsync();
        }


    }
}

