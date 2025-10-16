using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly VehicleBatteryMarketDbContext _context;
        private readonly IGenericRepository<Payment> _genericRepository;
        public PaymentRepository(VehicleBatteryMarketDbContext context, IGenericRepository<Payment> genericRepository)
        {
            _context = context;
            _genericRepository = genericRepository;
        }

        public async Task CreatePayment(Payment payment)
        {
            await _genericRepository.AddAsync(payment);
        }

        public async Task DeletePayment(long paymentId)
        {
           var payment = await GetPaymentById(paymentId);
              if (payment != null)
              {
                _genericRepository.Remove(payment);
            }
        }

        public async Task<Payment?> GetPaymentById(long paymentId)
        {
            return await _context.Payments.FirstOrDefaultAsync(x=>x.PaymentId == paymentId);
        }

        public async Task<List<Payment>?> GetPaymentsByOrderId(int orderId)
        {
            return await _context.Payments.Where(x => x.OrderId == orderId).ToListAsync();
        }

        public async Task UpdatePayment(Payment payment)
        {
            _genericRepository.Update(payment);
        }
    }
}
