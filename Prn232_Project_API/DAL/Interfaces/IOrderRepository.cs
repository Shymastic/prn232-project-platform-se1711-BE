using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IOrderRepository
    {
        Task CreateOrder(Order order);
        Task<Order?> GetOrderById(int orderId);
        Task<List<Order>> GetOrdersByBuyerId(int buyerId);
        Task<List<Order>> GetOrdersBySellerId(int sellerId);
        Task UpdateOrder(Order order);
        Task DeleteOrder(int orderId);
        Task<List<Order>> GetAllOrders();

    }
}
