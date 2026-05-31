using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceSystem.DAL;
using EcommerceSystem.BLL;
using Microsoft.OpenApi.Extensions;
using EcommerceSystem.Result;


namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        /*--------------------------------------------------*/
        private readonly IProductManager _productManager;

        public ProductsController(IProductManager productManager)
        {
            _productManager = productManager;
        }


        /*--------------------------------------------------*/
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductFilterDTO filter)
        {
            var result = await _productManager.GetFilteredProductsAsync(filter);
            return Ok(result);
        }
        /*--------------------------------------------------*/

        //get all
        [HttpGet]
        [Route("all products")]
        public async Task<ActionResult<List<Product>>> GetAll()
        {
            var result = await _productManager.GetAllProductsAsync();
            if (!result.Success)
                return BadRequest(result);
            //return StatusCode(200,products);
            return Ok(result);
        }
        //GetById
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById([FromRoute]int id)
        {
            var result= await _productManager.GetProductByIdAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductCreateDTO Dto)
        {
            var result = await _productManager.CreateProductAsync(Dto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        //put
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update([FromRoute] int id, [FromBody] ProductEditDTO product)
        {
            if (product.Id != id)
                return BadRequest(GeneralResult.NotFound("Product ID mismatch"));
             var result= await _productManager.UpdateProductAsync(product);
            return Ok(result);
        }
        //delete
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            var result = await _productManager.DeleteProductAsync(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
    }
}