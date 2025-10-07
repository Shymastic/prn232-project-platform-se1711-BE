using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Net.payOS;
using Net.payOS.Types;

namespace EVAndBatteryTradingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly PayOS _payOS;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(PayOS payOS, IConfiguration configuration, ILogger<PaymentController> logger)
        {
            _payOS = payOS;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("create-payment-link")]
        public async Task<IActionResult> CreatePaymentLink([FromBody] CreatePaymentRequest request)
        {
            try
            {
                // Generate unique order code (timestamp-based)
                int orderCode = int.Parse(DateTimeOffset.Now.ToString("ffffff"));

                var items = request.Items.Select(item => new ItemData(
                    item.Name,
                    item.Quantity,
                    item.Price
                )).ToList();

                var paymentData = new PaymentData(
                    orderCode: orderCode,
                    amount: request.TotalAmount,
                    description: request.Description ?? $"Payment for order {orderCode}",
                    items: items,
                    cancelUrl: $"{_configuration["PayOS:CancelUrl"]}?orderCode={orderCode}",
                    returnUrl: $"{_configuration["PayOS:ReturnUrl"]}?orderCode={orderCode}"
                );

                // Create payment link
                CreatePaymentResult createPayment = await _payOS.createPaymentLink(paymentData);

                // TODO: Save payment information to database
                // SavePaymentToDatabase(orderCode, request, createPayment);

                return Ok(new
                {
                    success = true,
                    orderCode = orderCode,
                    checkoutUrl = createPayment.checkoutUrl,
                    paymentLinkId = createPayment.paymentLinkId,
                    qrCode = createPayment.qrCode,
                    message = "Payment link created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment link");
                return BadRequest(new
                {
                    success = false,
                    message = "Failed to create payment link",
                    error = ex.Message
                });
            }
        }

        [HttpGet("payment-info/{orderCode}")]
        public async Task<IActionResult> GetPaymentInfo(int orderCode)
        {
            try
            {
                PaymentLinkInformation paymentInfo = await _payOS.getPaymentLinkInformation(orderCode);

                return Ok(new
                {
                    success = true,
                    orderCode = paymentInfo.orderCode,
                    amount = paymentInfo.amount,
                    amountPaid = paymentInfo.amountPaid,
                    amountRemaining = paymentInfo.amountRemaining,
                    status = paymentInfo.status,
                    transactions = paymentInfo.transactions,
                    createdAt = paymentInfo.createdAt,
                    canceledAt = paymentInfo.canceledAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment info for order {OrderCode}", orderCode);
                return NotFound(new
                {
                    success = false,
                    message = "Payment information not found",
                    error = ex.Message
                });
            }
        }

        [HttpPost("cancel-payment/{orderCode}")]
        public async Task<IActionResult> CancelPayment(int orderCode, [FromBody] CancelPaymentRequest request)
        {
            try
            {
                PaymentLinkInformation cancelledPayment = await _payOS.cancelPaymentLink(
                    orderCode,
                    request.CancellationReason
                );

                // TODO: Update payment status in database
                // UpdatePaymentStatusInDatabase(orderCode, "CANCELLED");

                return Ok(new
                {
                    success = true,
                    message = "Payment cancelled successfully",
                    orderCode = cancelledPayment.orderCode,
                    status = cancelledPayment.status
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling payment for order {OrderCode}", orderCode);
                return BadRequest(new
                {
                    success = false,
                    message = "Failed to cancel payment",
                    error = ex.Message
                });
            }
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> PayOSWebhook([FromBody] WebhookType webhookData)
        {
            try
            {
                // Verify webhook signature
                WebhookData verifiedData = _payOS.verifyPaymentWebhookData(webhookData);

                _logger.LogInformation("Webhook received for order {OrderCode} with status {Status}",
                    verifiedData.orderCode, verifiedData.code);

                // Handle different webhook codes
                switch (verifiedData.code)
                {
                    case "00": // Payment successful
                        await HandleSuccessfulPayment(verifiedData);
                        break;
                    case "01": // Payment failed
                        await HandleFailedPayment(verifiedData);
                        break;
                    case "02": // Payment cancelled
                        await HandleCancelledPayment(verifiedData);
                        break;
                    default:
                        _logger.LogWarning("Unknown webhook code: {Code}", verifiedData.code);
                        break;
                }

                return Ok(new { success = true, message = "Webhook processed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPost("confirm-webhook")]
        [AllowAnonymous]
        public IActionResult ConfirmWebhook([FromBody] string webhookUrl)
        {
            try
            {
                _payOS.confirmWebhook(webhookUrl);
                return Ok(new { success = true, message = "Webhook confirmed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming webhook");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("my-payments")]
        public async Task<IActionResult> GetMyPayments()
        {
            try
            {
                // TODO: Get user ID from claims
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // TODO: Retrieve payments from database for this user
                // var payments = await GetUserPaymentsFromDatabase(userId);

                return Ok(new
                {
                    success = true,
                    // payments = payments,
                    message = "Payment history retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment history");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        private async Task HandleSuccessfulPayment(WebhookData data)
        {
            _logger.LogInformation("Processing successful payment for order {OrderCode}", data.orderCode);

            // TODO: Implement your business logic here:
            // 1. Update order status to "PAID"
            // 2. Update payment record in database
            // 3. Send confirmation email to customer
            // 4. Trigger fulfillment process
            // 5. Update inventory if applicable

            await Task.CompletedTask;
        }

        private async Task HandleFailedPayment(WebhookData data)
        {
            _logger.LogWarning("Payment failed for order {OrderCode}", data.orderCode);

            // TODO: Implement your business logic here:
            // 1. Update order status to "PAYMENT_FAILED"
            // 2. Notify customer about failed payment
            // 3. Provide retry option

            await Task.CompletedTask;
        }

        private async Task HandleCancelledPayment(WebhookData data)
        {
            _logger.LogInformation("Payment cancelled for order {OrderCode}", data.orderCode);

            // TODO: Implement your business logic here:
            // 1. Update order status to "CANCELLED"
            // 2. Release reserved inventory
            // 3. Notify customer

            await Task.CompletedTask;
        }
    }

    // Request/Response Models
    public class CreatePaymentRequest
    {
        public int TotalAmount { get; set; }
        public string? Description { get; set; }
        public string? BuyerName { get; set; }
        public string? BuyerEmail { get; set; }
        public string? BuyerPhone { get; set; }
        public List<PaymentItem> Items { get; set; } = new();
    }

    public class PaymentItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
    }

    public class CancelPaymentRequest
    {
        public string CancellationReason { get; set; } = "Customer requested cancellation";
    }
}