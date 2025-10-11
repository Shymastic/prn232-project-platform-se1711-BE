using API.Services;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Net.payOS.Types;

namespace BLL.Interfaces
{
        public interface IPaymentService
        {
            Task<Payment> CreatePaymentAsync(CreatePaymentDto dto, string userId);
            Task<Payment?> GetPaymentByOrderCodeAsync(int orderCode);
            Task<List<Payment>> GetUserPaymentsAsync(string userId);
            Task UpdatePaymentStatusAsync(int orderCode, string status, WebhookData? webhookData = null);
            Task<bool> ProcessSuccessfulPaymentAsync(WebhookData webhookData);
            Task<bool> ProcessFailedPaymentAsync(WebhookData webhookData);
            Task<bool> ProcessCancelledPaymentAsync(WebhookData webhookData);
        }
}
