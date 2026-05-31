using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcommerceSystem;

namespace EcommerceSystem.DAL
{
    public interface IProductRepository: IGenericRepository<Product>
    {
        public Task<IEnumerable<Product>> GetAllWithCategoryAsync();
        public Task<Product?> GetByIdWithCategoryAsync(int id);
        Task<(IEnumerable<Product> Products, int TotalCount)> GetFilteredAsync(ProductFilterDTO filter);

    }
}
