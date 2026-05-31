using EcommerceSystem.Result;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public interface ICategoryManager
    {
        /*---------------------------------------------------*/
        public Task<GeneralResult<List<CategoryReadDTO>>> GetAllCategoriesAsync();
        /*---------------------------------------------------*/
        public Task<GeneralResult<CategoryReadDTO>> GetCategoryByIdAsync(int id);
        ///*---------------------------------------------------*/
        public  Task<GeneralResult<CategoryReadDTO>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO);
        ///*---------------------------------------------------*/
        public Task<GeneralResult<CategoryReadDTO>> UpdateCategoryAsync(CategoryEditDTO categoryEditDto);
        ///*---------------------------------------------------*/
        public  Task<GeneralResult<CategoryReadDTO>> DeleteCategoryAsync(int id);
        ///*---------------------------------------------------*/

    }
}
