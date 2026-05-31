using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class OrderRepository: GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext appDbContext) : base(appDbContext) {
        
        }
        /*----------------------------------------------------------------*/

        public async Task<List<Order>?> FindHistoryByUserIdAsync(string userId)
        {
            var orders= await _context.Orders.Include(o => o.Items).Where(o => o.UserId == userId).ToListAsync();
            if (orders is not null)
                return orders;
            else return null;
        }

        /*----------------------------------------------------------------*/
        public async Task<Order?> GetByUserIdAsync(string userId)
        {
            return await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.UserId == userId); ;
        }
    }
}
