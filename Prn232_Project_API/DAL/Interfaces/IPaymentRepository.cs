using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPaymentRepository
    {
        Task CreatePayment(Payment payment);
        Task<Payment?> GetPaymentById(long paymentId);
        Task<List<Payment>?> GetPaymentsByOrderId(int orderId);
        Task UpdatePayment(Payment payment);
        Task DeletePayment(long paymentId);
    }
}
