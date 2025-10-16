using BLL.Interfaces;
using DAL;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Net.payOS;
using Net.payOS.Types;

namespace API.Services
{

    public class PaymentService : IPaymentService
    {
        private readonly VehicleBatteryMarketDbContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(VehicleBatteryMarketDbContext context, ILogger<PaymentService> logger)
        {
            _context = context;
            _logger = logger;

        }

        public async Task<Payment> CreatePaymentAsync(CreatePaymentDto dto, string userId)
        {
            var payment = new Payment
            {
                ProviderRef = dto.OrderCode.ToString(),
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

/*            _logger.LogInformation("Payment created: OrderCode={OrderCode}, Amount={Amount}",
                payment.OrderCode, payment.Amount);*/

            return payment;
        }

        public async Task UpdatePaymentStatusAsync(int orderCode, string status, WebhookData? webhookData = null)
        {
            var payment = await GetPaymentByOrderCodeAsync(orderCode);
            if (payment == null)
            {
                _logger.LogWarning("Payment not found for OrderCode={OrderCode}", orderCode);
                return;
            }

            payment.Status = status;

/*            if (webhookData != null)
            {
                payment.AmountPaid = webhookData.data?.amount ?? 0;
                payment.AmountRemaining = payment.Amount - payment.AmountPaid;

                // Add transaction records
                if (webhookData.data?.transactions != null)
                {
                    foreach (var trans in webhookData.data.transactions)
                    {
                        var existingTrans = payment.Transactions
                            .FirstOrDefault(t => t.Reference == trans.reference);

                        if (existingTrans == null)
                        {
                            payment.Transactions.Add(new PaymentTransaction
                            {
                                Reference = trans.reference,
                                Amount = trans.amount,
                                AccountNumber = trans.accountNumber,
                                Description = trans.description,
                                TransactionDateTime = trans.transactionDateTime,
                                VirtualAccountName = trans.virtualAccountName,
                                VirtualAccountNumber = trans.virtualAccountNumber,
                                CounterAccountBankId = trans.counterAccountBankId,
                                CounterAccountBankName = trans.counterAccountBankName,
                                CounterAccountName = trans.counterAccountName,
                                CounterAccountNumber = trans.counterAccountNumber
                            });
                        }
                    }
                }
            }

            switch (status)
            {
                case "PAID":
                    payment.PaidAt = DateTime.UtcNow;
                    break;
                case "CANCELLED":
                    payment.CancelledAt = DateTime.UtcNow;
                    break;
                case "EXPIRED":
                    payment.ExpiredAt = DateTime.UtcNow;
                    break;
            }
*/
            await _context.SaveChangesAsync();

            _logger.LogInformation("Payment status updated: OrderCode={OrderCode}, Status={Status}",
                orderCode, status);
        }

        public async Task<bool> ProcessSuccessfulPaymentAsync(WebhookData webhookData)
        {
            try
            {
               /* await UpdatePaymentStatusAsync(webhookData.orderCode, "PAID", webhookData);

                // Find associated order and update status
                var order = await _context.Orders
                    .Include(o => o.Payment)
                    .FirstOrDefaultAsync(o => o.Payment != null && o.Payment.OrderCode == webhookData.orderCode);

                if (order != null)
                {
                    order.Status = "PAID";
                    order.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Order status updated to PAID: OrderId={OrderId}", order.Id);

                    // TODO: Additional business logic
                    // - Send confirmation email
                    // - Update inventory
                    // - Trigger fulfillment process
                }
*/
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing successful payment for OrderCode={OrderCode}",
                    webhookData.orderCode);
                return false;
            }
        }

        public Task<Payment?> GetPaymentByOrderCodeAsync(int orderCode)
        {
            throw new NotImplementedException();
        }

        public Task<List<Payment>> GetUserPaymentsAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ProcessFailedPaymentAsync(WebhookData webhookData)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ProcessCancelledPaymentAsync(WebhookData webhookData)
        {
            throw new NotImplementedException();
        }
    }

    // DTOs
    public class CreatePaymentDto
    {
        public int OrderCode { get; set; }
        public int Amount { get; set; }
        public int OrderId { get; set; }
        public string? Description { get; set; }
        public string? BuyerName { get; set; }
        public string? BuyerEmail { get; set; }
        public string? BuyerPhone { get; set; }
    }

}