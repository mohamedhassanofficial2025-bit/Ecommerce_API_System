using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using EcommerceSystem.Result;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    /*\
             Cart Management: 
        • Add to Cart 
        POST /api/cart 
        • Remove from Cart 
        DELETE /api/cart/{productId} 
        • Update Cart Item Quantity 
        PUT /api/cart 
        • Get User Cart 
        GET /api/cart*/
    public interface ICartManager
    {

        //GET /api/cart*/
        Task<GeneralResult<CartDTO?>> GetCartAsync();

        //POST /api/cart 
        Task<GeneralResult<CartDTO?>> AddToCartAsync(CartDTO cartDto);
        //DELETE /api/cart/{productId} 
        Task<GeneralResult<CartDTO?>> DeleteCartAsync(int id);
        //PUT /api/cart
        Task<GeneralResult<CartDTO?>> UpdateCartAsync(CartDTO cartDto);
    }
}
