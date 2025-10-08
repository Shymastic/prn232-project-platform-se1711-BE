using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class PaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        public PaymentService(IPaymentRepository paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }
        public async Task<PaymentPayOS> CreatePaymentPayOS(PaymentPayOS request)
        {
            DateTime expireDate = DateTime.UtcNow.AddMinutes(15);
            request.ExpireAt = (int)new DateTimeOffset(expireDate).ToUnixTimeSeconds();
            return request;
        }
    }
    public class PaymentPayOS
    {
        public int OrderId { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerEmail { get; set; }

        public string BuyerPhone { get; set; }
        public List<Item> Items { get; set; }
        public string CancelUrl { get; set; }
        public string ReturnUrl { get; set; }
        public int ExpireAt { get; set; }
        public string Signature { get; set; }
        
    }
    public class Item
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
    }
}
