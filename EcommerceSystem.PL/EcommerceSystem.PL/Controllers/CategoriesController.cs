using EcommerceSystem.BLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        /*--------------------------------------------------*/

        //inject ctor
        private readonly ICategoryManager _categoryManager;
        /*--------------------------------------------------*/

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }
        /*--------------------------------------------------*/

        [HttpGet]
        public async Task<ActionResult<List<CategoryReadDTO>>> GetAll()
        {
            var result = await _categoryManager.GetAllCategoriesAsync();
            if(!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CategoryReadDTO>> GetById([FromRoute]int id)
        {
            var result = await _categoryManager.GetCategoryByIdAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPost]
        public async Task<ActionResult<CategoryReadDTO>> Create([FromBody] CategoryCreateDTO Dto)
        {
            var result = await _categoryManager.CreateCategoryAsync(Dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryReadDTO>> Update([FromBody] CategoryEditDTO Dto)
        {
            var result = await _categoryManager.UpdateCategoryAsync(Dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult<CategoryReadDTO>> Delete(int id)
        {
           var result=await _categoryManager.DeleteCategoryAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        
    }
}
