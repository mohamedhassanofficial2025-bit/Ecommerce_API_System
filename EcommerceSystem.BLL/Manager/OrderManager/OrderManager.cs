using EcommerceSystem.DAL;
using EcommerceSystem.Result;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class OrderManager : IOrderManager
    {

        /*--------------------------------------------------*/
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderManager(IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        private async Task<string?> GetUserIdAsync()
        {
            var userId = _httpContextAccessor.HttpContext.User
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }

        /*--------------------------------------------------*/

        public async Task<GeneralResult<OrderDTO?>> GetOrderDetailsAsync(int orderId)
        {
            var order  = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if(order == null)
                return GeneralResult<OrderDTO?>.NotFound($"Order with ID {orderId} not found.");
            
            var dto = new OrderDTO
            {
                Id = order.Id,
                UserId = await GetUserIdAsync() ?? string.Empty,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = DateTime.UtcNow,
                Items = order?.Items?.Select(i => new OrderItemDTO
                {
                    Id= i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName= i.ProductName,
                }).ToList()
            };

            return GeneralResult<OrderDTO?>.IsSucces("Order details retrieved successfully.", dto);
        }
        /*--------------------------------------------------*/
        public async Task<GeneralResult<List<OrderDTO>>> GetOrdersHistoryAsync()
        {
            string UserId = await GetUserIdAsync() ?? string.Empty;
            var orders= await _unitOfWork.OrderRepository.FindHistoryByUserIdAsync(UserId);
            if(orders == null || orders.Count == 0)
                return GeneralResult<List<OrderDTO>>.NotFound($"No orders found for user with ID {UserId}.");
            var dtos = orders.Select(async order => new OrderDTO
            {
                Id = order.Id,
                UserId =UserId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = DateTime.UtcNow,
                Items = order?.Items?.Select(i => new OrderItemDTO
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName = i.ProductName,
                }).ToList()
            }).ToList();
            return GeneralResult<List<OrderDTO>>.IsSucces("Orders history retrieved successfully.", dtos.Select(t => t.Result).ToList());
        }
        /*--------------------------------------------------*/
        public async Task<GeneralResult<bool>> CancelOrderAsync(int orderId)
        {
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if (order == null)
                return GeneralResult<bool>.NotFound($"Order with ID {orderId} not found.");
            // Add logic to cancel the order here
            _unitOfWork.OrderRepository.Delete(order);
            await _unitOfWork.saveChangesAsync(); 
            return GeneralResult<bool>.IsSucces("Order cancelled successfully.", true);
        }
        /*--------------------------------------------------*/
        public async Task<GeneralResult<OrderDTO?>> PlaceOrderAsync(OrderDTO orderDto)
        {
            //validate
            //map to entity
            var userId= await GetUserIdAsync() ?? orderDto.UserId;
            var order = new Order
            {
                UserId = userId,
                TotalAmount = orderDto.TotalAmount,
                CreatedAt = DateTime.UtcNow,
                Status = orderDto.Status,
                Items = orderDto.Items?.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName= i.ProductName,
                }).ToList()
            };
            _unitOfWork.OrderRepository.Insert(order);
            await _unitOfWork.saveChangesAsync();
            var dto= new OrderDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.Items?.Select(i => new OrderItemDTO
                {
                    Id= i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName= i.ProductName,
                }).ToList()
            };  
            return GeneralResult<OrderDTO?>.IsSucces("Order placed successfully.", orderDto);
        }
        /*--------------------------------------------------*/
        public async Task<GeneralResult<bool>> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if (order == null)
                return GeneralResult<bool>.NotFound($"Order with ID {orderId} not found.");
            order.Status = newStatus;
            await _unitOfWork.saveChangesAsync();
            return GeneralResult<bool>.IsSucces("Order status updated successfully.", true);
        }
    }
}
