using BLL.DTO;
using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Net.payOS;
using Net.payOS.Types;

namespace BLL.Services
{

    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IPaymentRepository paymentRepository, ILogger<PaymentService> logger)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        public async Task CreatePayment(Payment payment)
        {
            await _paymentRepository.CreatePayment(payment);
        }

        public async Task DeletePayment(int paymentId)
        {
            await _paymentRepository.DeletePayment(paymentId);
        }

        public async Task<PaymentResponse?> GetPaymentById(int paymentId)
        {
            var payment = await _paymentRepository.GetPaymentById(paymentId);
            if (payment == null)
                return null;

            return new PaymentResponse
            {
                PaymentId = payment.PaymentId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Provider = payment.Provider,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<List<PaymentResponse>?> GetPaymentsByOrderId(int orderId)
        {
            var paymentList = await _paymentRepository.GetPaymentsByOrderId(orderId);

            if (paymentList == null || !paymentList.Any())
                return null;

            return paymentList.Select(payment => new PaymentResponse
            {
                PaymentId = payment.PaymentId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Provider = payment.Provider,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt
            }).ToList();
        }

        public async Task UpdatePayment(Payment payment)
        {
            await _paymentRepository.UpdatePayment(payment);
        }
    }

}