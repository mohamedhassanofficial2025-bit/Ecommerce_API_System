
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public interface ICategoryRepository: IGenericRepository<Category>
    {
        public Task<IEnumerable<Category>> GetAllWithProductsAsync();
        public Task<Category?> GetByIdWithProductsAsync(int id);
    }
}
