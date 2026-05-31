using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext appDbContext) : base(appDbContext)
        {

        }

        /*-------------------------------------------------------------------*/

        public Task<Cart?> GetByUserIdAsync(string userId)
        {
            return _context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        }



    }
}
