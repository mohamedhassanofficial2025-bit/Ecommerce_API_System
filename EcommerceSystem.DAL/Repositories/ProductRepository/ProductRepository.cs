using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext appDbContext) : base(appDbContext)
        {

        }

        public async Task<IEnumerable<Product>> GetAllWithCategoryAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product?> GetByIdWithCategoryAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<(IEnumerable<Product> Products, int TotalCount)> GetFilteredAsync(ProductFilterDTO filter)
        {
            var query = _context.Products
                                .Include(p => p.Category)
                                .AsQueryable();

            // --- Filtering ---
            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(p => p.Title.ToLower().Contains(filter.Title.ToLower()));

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            // --- Total count before pagination ---
            var totalCount = await query.CountAsync();

            // --- Pagination ---
            var products = await query
                .OrderBy(p => p.Id)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (products, totalCount);
        }
    }
}
