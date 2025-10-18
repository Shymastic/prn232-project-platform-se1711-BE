using BLL.DTO;
using BLL.Interfaces;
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
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task CreateOrder(Order order)
        {
            await _orderRepository.CreateOrder(order);
        }

        public async Task DeleteOrder(int orderId)
        {
            await _orderRepository.DeleteOrder(orderId);
        }

        public async Task<List<OrderResponse>?> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();
            if (orders == null || !orders.Any() ) return null;
            return orders.Select(order => new OrderResponse
            {
                OrderId = order.OrderId,
                ListingId = order.ListingId,
                BuyerId = order.BuyerId,
                SellerId = order.SellerId,
                OrderAmount = order.OrderAmount,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt
            }).ToList();
        }

        public async Task<OrderResponse?> GetOrderById(int orderId)
        {
            var order = await _orderRepository.GetOrderById(orderId);
            if (order == null) return null;
            return new OrderResponse
            {
                OrderId = order.OrderId,
                ListingId = order.ListingId,
                BuyerId = order.BuyerId,
                SellerId = order.SellerId,
                OrderAmount = order.OrderAmount,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt
            };
        }

        public async Task<List<OrderResponse>?> GetOrdersByBuyerId(int buyerId)
        {
            var orders = await _orderRepository.GetOrdersByBuyerId(buyerId);
            if (orders == null || !orders.Any()) return null;
            return orders.Select(order => new OrderResponse
            {
                OrderId = order.OrderId,
                ListingId = order.ListingId,
                BuyerId = order.BuyerId,
                SellerId = order.SellerId,
                OrderAmount = order.OrderAmount,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt
            }).ToList();
        }

        public async Task<List<OrderResponse>?> GetOrdersBySellerId(int sellerId)
        {
            var orders = await _orderRepository.GetOrdersBySellerId(sellerId);
            if (orders == null || orders.Any() ) return null;
            return orders.Select(order => new OrderResponse
            {
                OrderId = order.OrderId,
                ListingId = order.ListingId,
                BuyerId = order.BuyerId,
                SellerId = order.SellerId,
                OrderAmount = order.OrderAmount,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt
            }).ToList();
        }

        public async Task UpdateOrder(Order order)
        {
            await _orderRepository.UpdateOrder(order);
        }
    }
}
