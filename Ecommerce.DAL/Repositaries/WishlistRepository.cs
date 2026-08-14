using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class WishlistRepository : GenericRepo<WishlistItem> , IWishlistRepository
    {
        private readonly AppDbContext _context;

        public WishlistRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<WishlistItem>> GetByUserIdAsync(string userId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        public async Task<WishlistItem?> GetByUserAndProductAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}
