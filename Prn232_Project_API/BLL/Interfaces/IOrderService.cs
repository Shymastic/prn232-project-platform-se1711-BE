using BLL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IOrderService
    {
        Task CreateOrder(OrderCreateRequest order);
        Task<OrderResponse?> GetOrderById(int orderId);
        Task<List<OrderResponse>> GetOrdersByBuyerId(int buyerId);
        Task<List<OrderResponse>> GetOrdersBySellerId(int sellerId);
        Task UpdateOrder(int orderId, OrderUpdateRequest order);
        Task DeleteOrder(int orderId);
        Task<List<OrderResponse>?> GetAllOrders();
    }
}
