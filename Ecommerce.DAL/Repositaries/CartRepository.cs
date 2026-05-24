using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class CartRepository:GenericRepo<Cart> , ICartRepository
    {

        public CartRepository(AppDbContext _context):base(_context)
        {
            
        }
    }
}
