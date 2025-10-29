using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EVAndBatteryTradingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        // ✅ Create Order
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreateRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { success = false, message = "Request body is required." });
                }

                await _orderService.CreateOrder(request);

                return Ok(new
                {
                    success = true,
                    message = "Order created successfully"
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating order");
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation creating order");
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get Order by ID
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            try
            {
                if (orderId <= 0)
                    return BadRequest(new { success = false, message = "Invalid order ID." });

                var order = await _orderService.GetOrderById(orderId);
                if (order == null)
                    return NotFound(new { success = false, message = "Order not found." });

                return Ok(new { success = true, data = order, message = "Order retrieved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", orderId);
                return StatusCode(500, new { success = false, message = "Error retrieving order", error = ex.Message });
            }
        }

        // ✅ Get All Orders
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrders();

                if (orders.Count == 0)
                    return NotFound(new { success = false, message = "No orders found." });

                return Ok(new
                {
                    success = true,
                    count = orders.Count,
                    data = orders,
                    message = "Orders retrieved successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                return StatusCode(500, new { success = false, message = "Error retrieving orders", error = ex.Message });
            }
        }

        // ✅ Get Orders by Buyer
        [HttpGet("buyer/{buyerId:int}")]
        public async Task<IActionResult> GetOrdersByBuyerId(int buyerId)
        {
            try
            {
                if (buyerId <= 0)
                    return BadRequest(new { success = false, message = "Invalid buyer ID." });

                var orders = await _orderService.GetOrdersByBuyerId(buyerId);

                if (!orders.Any())
                    return NotFound(new { success = false, message = "No orders found for this buyer." });

                return Ok(new
                {
                    success = true,
                    count = orders.Count,
                    data = orders,
                    message = "Orders retrieved successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for buyer {BuyerId}", buyerId);
                return StatusCode(500, new { success = false, message = "Error retrieving buyer orders", error = ex.Message });
            }
        }

        // ✅ Get Orders by Seller
        [HttpGet("seller/{sellerId:int}")]
        public async Task<IActionResult> GetOrdersBySellerId(int sellerId)
        {
            try
            {
                if (sellerId <= 0)
                    return BadRequest(new { success = false, message = "Invalid seller ID." });

                var orders = await _orderService.GetOrdersBySellerId(sellerId);

                if (!orders.Any())
                    return NotFound(new { success = false, message = "No orders found for this seller." });

                return Ok(new
                {
                    success = true,
                    count = orders.Count,
                    data = orders,
                    message = "Orders retrieved successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for seller {SellerId}", sellerId);
                return StatusCode(500, new { success = false, message = "Error retrieving seller orders", error = ex.Message });
            }
        }

        // ✅ Update Order
        [HttpPut("{orderId:int}")]
        public async Task<IActionResult> UpdateOrder(int orderId, [FromBody] OrderUpdateRequest request)
        {
            try
            {
                if (orderId <= 0 || request == null)
                    return BadRequest(new { success = false, message = "Invalid order ID or request body." });

                await _orderService.UpdateOrder(orderId, request);

                return Ok(new { success = true, message = "Order updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Order not found for update (ID: {OrderId})", orderId);
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid update data for order {OrderId}", orderId);
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId}", orderId);
                return StatusCode(500, new { success = false, message = "Error updating order", error = ex.Message });
            }
        }

        // ✅ Delete Order
        [HttpDelete("{orderId:int}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            try
            {
                if (orderId <= 0)
                    return BadRequest(new { success = false, message = "Invalid order ID." });

                await _orderService.DeleteOrder(orderId);

                return Ok(new { success = true, message = "Order deleted successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Attempt to delete non-existing order {OrderId}", orderId);
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", orderId);
                return StatusCode(500, new { success = false, message = "Error deleting order", error = ex.Message });
            }
        }

        // ✅ Get Orders for Current User
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
                    return Unauthorized(new { success = false, message = "Invalid or missing user token." });

                var orders = await _orderService.GetOrdersByBuyerId(parsedUserId);

                return Ok(new
                {
                    success = true,
                    count = orders.Count,
                    data = orders,
                    message = "Your orders retrieved successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current user's orders");
                return StatusCode(500, new { success = false, message = "Error retrieving your orders", error = ex.Message });
            }
        }
    }
}
