using BLL.DTO;
using BLL.Interfaces;
using DAL.Models;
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

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                if (request == null || request.ListingId <= 0 || request.BuyerId <= 0 || request.SellerId <= 0 || request.OrderAmount <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid order data"
                    });
                }

                var order = new Order
                {
                    ListingId = request.ListingId,
                    BuyerId = request.BuyerId,
                    SellerId = request.SellerId,
                    OrderAmount = request.OrderAmount,
                    OrderStatus = "pending",
                    CreatedAt = DateTime.UtcNow
                };

                await _orderService.CreateOrder(order);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        orderId = order.OrderId,
                        listingId = order.ListingId,
                        buyerId = order.BuyerId,
                        sellerId = order.SellerId,
                        orderAmount = order.OrderAmount,
                        orderStatus = order.OrderStatus,
                        createdAt = order.CreatedAt
                    },
                    message = "Order created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            try
            {
                if (orderId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid order ID"
                    });
                }

                var orderResponse = await _orderService.GetOrderById(orderId);

                if (orderResponse == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Order not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = orderResponse,
                    message = "Order retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", orderId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving order",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var ordersResponse = await _orderService.GetAllOrders();

                if (ordersResponse == null || ordersResponse.Count == 0)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No orders found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = ordersResponse,
                    count = ordersResponse.Count,
                    message = "Orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving orders",
                    error = ex.Message
                });
            }
        }

        [HttpGet("buyer/{buyerId}")]
        public async Task<IActionResult> GetOrdersByBuyerId(int buyerId)
        {
            try
            {
                if (buyerId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid buyer ID"
                    });
                }

                var ordersResponse = await _orderService.GetOrdersByBuyerId(buyerId);

                if (ordersResponse == null || ordersResponse.Count == 0)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No orders found for this buyer"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = ordersResponse,
                    count = ordersResponse.Count,
                    message = "Orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for buyer {BuyerId}", buyerId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving orders",
                    error = ex.Message
                });
            }
        }

        [HttpGet("seller/{sellerId}")]
        public async Task<IActionResult> GetOrdersBySellerId(int sellerId)
        {
            try
            {
                if (sellerId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid seller ID"
                    });
                }

                var ordersResponse = await _orderService.GetOrdersBySellerId(sellerId);

                if (ordersResponse == null || ordersResponse.Count == 0)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No orders found for this seller"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = ordersResponse,
                    count = ordersResponse.Count,
                    message = "Orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for seller {SellerId}", sellerId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving orders",
                    error = ex.Message
                });
            }
        }

        [HttpPut("{orderId}")]
        public async Task<IActionResult> UpdateOrder(int orderId, [FromBody] UpdateOrderRequest request)
        {
            try
            {
                if (orderId <= 0 || request == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid order ID or request"
                    });
                }

                var order = await _orderService.GetOrderById(orderId);

                if (order == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Order not found"
                    });
                }

                if (!string.IsNullOrEmpty(request.OrderStatus))
                {
                    order.OrderStatus = request.OrderStatus;
                }
                Order update = new Order
                {
                    OrderId = order.OrderId,
                    ListingId = order.ListingId,
                    BuyerId = order.BuyerId,
                    SellerId = order.SellerId,
                    OrderAmount = order.OrderAmount,
                    OrderStatus = order.OrderStatus,
                    CreatedAt = order.CreatedAt
                };
                await _orderService.UpdateOrder(update);

                return Ok(new
                {
                    success = true,
                    data = order,
                    message = "Order updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId}", orderId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating order",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            try
            {
                if (orderId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid order ID"
                    });
                }

                var order = await _orderService.GetOrderById(orderId);

                if (order == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Order not found"
                    });
                }

                await _orderService.DeleteOrder(orderId);

                return Ok(new
                {
                    success = true,
                    message = "Order deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", orderId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error deleting order",
                    error = ex.Message
                });
            }
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
                {
                    return Unauthorized(new { success = false, message = "Invalid user" });
                }

                var buyerOrders = await _orderService.GetOrdersByBuyerId(parsedUserId);

                return Ok(new
                {
                    success = true,
                    data = buyerOrders,
                    count = buyerOrders?.Count ?? 0,
                    message = "Your orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user orders");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving orders",
                    error = ex.Message
                });
            }
        }
    }

}