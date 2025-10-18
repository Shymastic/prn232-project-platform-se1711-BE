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
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(VehicleBatteryMarketDbContext context) : base(context)
        {
        }

        public async Task CreateOrder(Order order)
        {
            await AddAsync(order);
        }

        public async Task DeleteOrder(int orderId)
        {
            var order = await GetByIdAsync(orderId);
            if (order != null)
            {
                Remove(order);
            }
        }

        public async Task<Order?> GetOrderById(int orderId)
        {
            return await GetByIdAsync(orderId);
        }

        public Task<List<Order>> GetOrdersByBuyerId(int buyerId)
        {
            return _context.Orders.Where(o => o.BuyerId == buyerId).ToListAsync();
        }
        public Task<List<Order>> GetOrdersBySellerId(int sellerId)
        {
            return _context.Orders.Where(o => o.SellerId == sellerId).ToListAsync();
        }

        public async Task UpdateOrder(Order order)
        {
            Update(order);
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders.ToListAsync();
        }
    }
}
