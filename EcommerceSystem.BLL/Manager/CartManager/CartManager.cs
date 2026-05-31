using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using EcommerceSystem.Result;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class CartManager : ICartManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartManager(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        // Then inside any method, get the user like this:
        private async Task<string?> GetUserIdAsync()
        {
            var userId = _httpContextAccessor.HttpContext.User
                             .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }
        /*----------------------------------------------------------------*/
        public async Task<GeneralResult<CartDTO?>> GetCartAsync()
        {
            string userId = await GetUserIdAsync() ?? string.Empty;
            var src= await _unitOfWork.CartRepository
                            .GetByUserIdAsync(userId);
            
            
            if (src == null)
                return GeneralResult<CartDTO?>.NotFound("Item Not Found");
            var Dto = new CartDTO()
            {
                Id = src.Id,
                UserId = userId,
                Items = src.Items.Select(async i => new CartItemDTO()
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = (await _unitOfWork.ProductRepository.GetByIdAsync(i.ProductId))?.Title ?? "Unknown",
                    UnitPrice = (await _unitOfWork.ProductRepository.GetByIdAsync(i.ProductId))?.Price ?? 0,
                    Quantity = i.Quantity
                }).Select(t => t.Result).ToList()

            };
            return GeneralResult<CartDTO?>.IsSucces("Item Found", Dto);
        }
        /*----------------------------------------------------------------*/
        public async Task<GeneralResult<CartDTO?>> AddToCartAsync(CartDTO cartDto)
        {
            if(cartDto == null)
                return GeneralResult<CartDTO?>.Failure("error in request", null);
            var cart = new Cart()
            {
                Id = cartDto.Id,
                UserId = await GetUserIdAsync() ?? string.Empty,
                Items = cartDto?.Items.Select(i => new CartItem()
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    CartId = cartDto.Id,
                }).ToList()
            };
            //add the cart
            _unitOfWork.CartRepository.Insert(cart);

            await _unitOfWork.saveChangesAsync();
            return GeneralResult<CartDTO?>.IsSucces("Item Added", cartDto);
        }
        /*----------------------------------------------------------------*/
        public async Task<GeneralResult<CartDTO?>> DeleteCartAsync(int id)
        {
            var cart = await _unitOfWork.CartRepository.GetByIdAsync(id);
            if (cart == null)
                return GeneralResult<CartDTO?>.NotFound("Item Not Found");
            _unitOfWork.CartRepository.Delete(cart);
            await _unitOfWork.saveChangesAsync();
            return GeneralResult<CartDTO?>.IsSucces("Item Deleted", null);
        }
        /*----------------------------------------------------------------*/

        public async Task<GeneralResult<CartDTO?>> UpdateCartAsync(CartDTO cartDto)
        {
            if(cartDto == null)
                return GeneralResult<CartDTO?>.Failure("error in request", null);   
            var cart = await _unitOfWork.CartRepository.GetByIdAsync(cartDto.Id);
            if(cart == null)
                return GeneralResult<CartDTO?>.NotFound("Item Not Found");
            cart.Id= cartDto.Id;
            cart.UserId = await GetUserIdAsync() ?? string.Empty;
            cart.Items = cartDto.Items.Select(i => new CartItem()
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                CartId = cartDto.Id,
            }).ToList();

            await _unitOfWork.saveChangesAsync();

            var updatedCart = new CartDTO()
            {
                Id = cart.Id,
                UserId = await GetUserIdAsync() ?? string.Empty,
                Items = cart.Items.Select(async i => new CartItemDTO()
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = (await _unitOfWork.ProductRepository.GetByIdAsync(i.ProductId))?.Title ?? "Unknown",
                    UnitPrice = (await _unitOfWork.ProductRepository.GetByIdAsync(i.ProductId))?.Price ?? 0,
                    Quantity = i.Quantity
                }).Select(t => t.Result).ToList()
            };
            return GeneralResult<CartDTO?>.IsSucces("Item Updated", cartDto);
        }
        /*----------------------------------------------------------------*/
    }
}
