using BLL.DTO;
using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EVAndBatteryTradingAPI.Controllers
{
    [Route("api/payments")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentRepository paymentRepository, ILogger<PaymentController> logger)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
        {
            try
            {
                if (request == null || request.OrderId <= 0 || request.Amount <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid order ID or amount"
                    });
                }

                var payment = new Payment
                {
                    OrderId = request.OrderId,
                    Amount = request.Amount,
                    Provider = request.Provider ?? "Cash",
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                await _paymentRepository.CreatePayment(payment);

                return Ok(new
                {
                    success = true,
                    data = new PaymentResponse
                    {
                        PaymentId = payment.PaymentId,
                        OrderId = payment.OrderId,
                        Amount = payment.Amount,
                        Provider = payment.Provider,
                        Status = payment.Status,
                        CreatedAt = payment.CreatedAt
                    },
                    message = "Payment created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetPaymentById(int paymentId)
        {
            try
            {
                if (paymentId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid payment ID"
                    });
                }

                var payment = await _paymentRepository.GetPaymentById(paymentId);

                if (payment == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Payment not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = payment,
                    message = "Payment retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment {PaymentId}", paymentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving payment",
                    error = ex.Message
                });
            }
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetPaymentsByOrder(int orderId)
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

                var payments = await _paymentRepository.GetPaymentsByOrderId(orderId);

                if (payments == null || payments.Count == 0)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No payments found for this order"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = payments,
                    count = payments.Count,
                    message = "Payments retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payments for order {OrderId}", orderId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving payments",
                    error = ex.Message
                });
            }
        }

        [HttpPut("{paymentId}")]
        public async Task<IActionResult> UpdatePayment(int paymentId, [FromBody] UpdatePaymentRequest request)
        {
            try
            {
                if (paymentId <= 0 || request == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid payment ID or request"
                    });
                }

                var payment = await _paymentRepository.GetPaymentById(paymentId);

                if (payment == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Payment not found"
                    });
                }

                if (!string.IsNullOrEmpty(request.Status))
                {
                    payment.Status = request.Status;
                }

                if (!string.IsNullOrEmpty(request.ProviderRef))
                {
                    payment.ProviderRef = request.ProviderRef;
                }

                await _paymentRepository.UpdatePayment(payment);

                return Ok(new
                {
                    success = true,
                    data = payment,
                    message = "Payment updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment {PaymentId}", paymentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating payment",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("{paymentId}")]
        public async Task<IActionResult> DeletePayment(int paymentId)
        {
            try
            {
                if (paymentId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid payment ID"
                    });
                }

                var payment = await _paymentRepository.GetPaymentById(paymentId);

                if (payment == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Payment not found"
                    });
                }

                await _paymentRepository.DeletePayment(paymentId);

                return Ok(new
                {
                    success = true,
                    message = "Payment deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment {PaymentId}", paymentId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error deleting payment",
                    error = ex.Message
                });
            }
        }
    }


}