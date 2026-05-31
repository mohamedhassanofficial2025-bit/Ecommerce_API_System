using EcommerceSystem.BLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        /*--------------------------------------------------*/
        private readonly IOrderManager _orderManager;

        public OrderController(IOrderManager orderManager)
        {
            _orderManager = orderManager;
        }
        /*--------------------------------------------------*/
        [HttpGet]
        [Route("Order")]
        public async Task<ActionResult> GetHistory()
        {
            var result = await _orderManager.GetOrdersHistoryAsync();
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpGet]
        [Route("Order/{id}")]
        public async Task<ActionResult> GetOrder(int id)
        {
            var result = await _orderManager.GetOrderDetailsAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPost]
        [Route("Order")]
        public async Task<ActionResult> GetOrderDetail(OrderDTO orderDTO)
        {
            var result = await _orderManager.PlaceOrderAsync(orderDTO);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpPut]
        [Route("Order/{id}/{status}")]
        public async Task<ActionResult> UpdateOrderStatus([FromQuery] int id, [FromQuery] string status)
        {
            var result = await _orderManager.UpdateOrderStatusAsync(id, status);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
        [HttpDelete]
        [Route("Order/{id}")]
        public async Task<ActionResult> CancelOrder(int id)
        {
            var result = await _orderManager.CancelOrderAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*--------------------------------------------------*/
    }
}
