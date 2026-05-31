using EcommerceSystem.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    /*
        Order Management: 
        • Place Order 
        POST /api/orders  
        • View Orders History 
        GET /api/orders  
        • Get Order Details 
        GET /api/orders/{id} 
        */
    public interface IOrderManager
    {
           Task<GeneralResult<OrderDTO?>> PlaceOrderAsync(OrderDTO orderDto);
           Task<GeneralResult<List<OrderDTO>>> GetOrdersHistoryAsync();
           Task<GeneralResult<OrderDTO?>> GetOrderDetailsAsync(int orderId);
           Task<GeneralResult<bool>> UpdateOrderStatusAsync(int orderId, string newStatus);
           Task<GeneralResult<bool>> CancelOrderAsync(int orderId);
    }
}
