using EcommerceSystem.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public interface IProductManager
    {
        /*---------------------------------------------------*/
        public Task<GeneralResult<List<ProductReadDTO>>> GetAllProductsAsync();
        /*---------------------------------------------------*/
        public Task<GeneralResult<ProductReadDTO>> GetProductByIdAsync(int id);
        /*---------------------------------------------------*/
        public Task<GeneralResult<ProductReadDTO>> CreateProductAsync(ProductCreateDTO productCreateDto);
        ///*---------------------------------------------------*/
        public Task<GeneralResult<ProductReadDTO>> UpdateProductAsync(ProductEditDTO productEditDto);
        ///*---------------------------------------------------*/
        public Task<GeneralResult<ProductReadDTO>> DeleteProductAsync(int id);
        ///*---------------------------------------------------*/
        //public List<CategoryReadDTO>? GetCategoryList();
        ///*---------------------------------------------------*/
        Task<PaginatedResultDTO<ProductEditDTO>> GetFilteredProductsAsync(ProductFilterDTO filter);
    }
}
