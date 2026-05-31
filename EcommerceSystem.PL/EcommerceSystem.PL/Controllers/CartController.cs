using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        /*
         Add to Cart
        POST /api/cart 
        • Remove from Cart
        DELETE /api/cart/{productId
            } 
        • Update Cart Item Quantity
        PUT / api / cart
        • Get User Cart
        GET /api/cart*/

        /*--------------------------------------------------*/
        private readonly ICartManager _cartManager;

        public CartController(ICartManager cartManager)
        {
            _cartManager = cartManager;
        }
        /*--------------------------------------------------*/
        [HttpGet]
        [Route("Cart")]
        public async Task<ActionResult> Get()
        {
            var result = await _cartManager.GetCartAsync();
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPost]
        [Route("Cart")]
        public async Task<ActionResult> AddToCart([FromBody] CartDTO cart)
        {
            var result = await _cartManager.AddToCartAsync(cart);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPut]
        [Route("Cart")]
        public async Task<ActionResult> UpdateCartItem([FromBody] CartDTO cart)
        {
            var result = await _cartManager.UpdateCartAsync(cart);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpDelete]
        [Route("Cart/{productId}")]
        public async Task<ActionResult> RemoveFromCart(int productId)
        {
            var result = await _cartManager.DeleteCartAsync(productId);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}