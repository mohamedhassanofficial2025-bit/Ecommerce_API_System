using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public interface IOrderRepository: IGenericRepository<Order>
    {
        Task<Order?> GetByUserIdAsync(string userId);
        Task<List<Order>?> FindHistoryByUserIdAsync(string userId);
    }
}
