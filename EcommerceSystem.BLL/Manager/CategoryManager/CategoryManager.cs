using EcommerceSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcommerceSystem.Result;
namespace EcommerceSystem.BLL
{
    public class CategoryManager : ICategoryManager
    {
        ///*---------------------------------------------------*/
        private readonly IUnitOfWork _unitOfWork;

        public CategoryManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        ///*---------------------------------------------------*/

        public async Task<GeneralResult<List<CategoryReadDTO>>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.CategoryRepository.GetAllWithProductsAsync();
            
            if (categories == null)
                return GeneralResult<List<CategoryReadDTO>>.Failure("Error in Getting Data", null);


            var data = categories.Select(c => new CategoryReadDTO()
            {
                Id = c.Id,
                Name = c.Name,
                Products = c.Products.Select(p => new ProductReadDTO()
                {
                    Id= p.Id,
                    Title = p.Title,
                    Description= p.Description,
                    Count = p.Count,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                }).ToList()
            }).ToList();
            return GeneralResult<List<CategoryReadDTO>>.IsSucces("success", data);
        }
        ///*---------------------------------------------------*/

        public async Task<GeneralResult<CategoryReadDTO>> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdWithProductsAsync(id);
            if (category == null)
                return GeneralResult<CategoryReadDTO>.NotFound("Category Not Found"); ;
            var Dto= new CategoryReadDTO()
            {
                Id = category.Id,
                Name = category.Name,
                Products = category.Products.Select(p => new ProductReadDTO()
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Count = p.Count,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                }).ToList()
            };
            return GeneralResult<CategoryReadDTO>.IsSucces("success", Dto);
        }
        ///*---------------------------------------------------*/

        public async Task<GeneralResult<CategoryReadDTO>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO)
        {
            //validators
            //map on categoryCreateDTO
            if (categoryCreateDTO == null)
            {
                return GeneralResult<CategoryReadDTO>.Failure("Error in Input", null);
            }

            Category c = new Category()
            {
                Name = categoryCreateDTO.Name,
            };
            _unitOfWork.CategoryRepository.Insert(c);
            await _unitOfWork.saveChangesAsync();

            //get the data
            var data = new CategoryReadDTO() {
                Id = c.Id,
                Name= c.Name,
            };

            return GeneralResult<CategoryReadDTO>.IsSucces("Success", data);
        }
        ///*---------------------------------------------------*/

        public async Task<GeneralResult<CategoryReadDTO>> UpdateCategoryAsync(CategoryEditDTO categoryEditDto)
        {
            
            var category = await _unitOfWork.CategoryRepository.GetByIdWithProductsAsync(categoryEditDto.Id);
            if (category == null)
                return GeneralResult<CategoryReadDTO>.NotFound("Category Not Found!");
            category.Name= categoryEditDto.Name;
            await _unitOfWork.saveChangesAsync();

            var Dto = new CategoryReadDTO()
            {
                Id = category.Id,
                Name = category.Name,
                Products = category.Products.Select(p => new ProductReadDTO()
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Count = p.Count,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                }).ToList()
            };
            return GeneralResult<CategoryReadDTO>.IsSucces("Success", Dto);
        }
        ///*---------------------------------------------------*/

        public async Task<GeneralResult<CategoryReadDTO>> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return GeneralResult<CategoryReadDTO>.NotFound("Category not found");
            }
            _unitOfWork.CategoryRepository.Delete(category);
            await _unitOfWork.saveChangesAsync();
            return GeneralResult<CategoryReadDTO>.IsSucces("Category deleted successfully", null);
        }



    }
}
