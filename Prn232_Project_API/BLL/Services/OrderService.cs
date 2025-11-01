using BLL.DTO;
using BLL.Interfaces;
using DAL.Enums;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IListingRepository _listingRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            IListingRepository listingRepository,
            IMemberRepository memberRepository,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _listingRepository = listingRepository;
            _memberRepository = memberRepository;
            _logger = logger;
        }

        public async Task CreateOrder(OrderCreateRequest request)
        {
            if (request.OrderAmount <= 0)
            {
                _logger.LogWarning("Attempted to create order with non-positive amount.");
                throw new ArgumentException("Order amount must be greater than zero.");
            }

            if (request.BuyerId <= 0 || request.SellerId <= 0)
            {
                _logger.LogWarning("Invalid BuyerId or SellerId during order creation.");
                throw new ArgumentException("Invalid BuyerId or SellerId.");
            }

            if (request.BuyerId == request.SellerId)
            {
                _logger.LogWarning("Attempted to create order with same Buyer and Seller.");
                throw new InvalidOperationException("Buyer and Seller cannot be the same user.");
            }

            if (await _orderRepository.GetOrdersByBuyerId(request.BuyerId) is { Count: > 50 })
            {
                _logger.LogWarning("Buyer {BuyerId} has reached max active orders.", request.BuyerId);
                throw new InvalidOperationException("Buyer has too many active orders.");
            }

            var order = new Order
            {
                ListingId = request.ListingId,
                BuyerId = request.BuyerId,
                SellerId = request.SellerId,
                OrderAmount = request.OrderAmount,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepository.CreateOrder(order);
            _logger.LogInformation("Order created successfully (ListingId: {ListingId}, BuyerId: {BuyerId})",
                request.ListingId, request.BuyerId);
        }

        public async Task DeleteOrder(int orderId)
        {
            var existingOrder = await _orderRepository.GetOrderById(orderId);
            if (existingOrder == null)
            {
                _logger.LogWarning("Attempted to delete non-existing order (ID: {OrderId})", orderId);
                throw new KeyNotFoundException("Order not found.");
            }

            await _orderRepository.DeleteOrder(orderId);
            _logger.LogInformation("Order deleted successfully (ID: {OrderId})", orderId);
        }

        public async Task<OrderResponse?> GetOrderById(int orderId)
        {
            var order = await _orderRepository.GetOrderById(orderId);
            if (order == null) return null;

            return await MapToResponseAsync(order);
        }

        public async Task<List<OrderResponse>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();
            if (orders == null || orders.Count == 0)
            {
                _logger.LogInformation("No orders found in database.");
                return new List<OrderResponse>();
            }

            var responses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                responses.Add(await MapToResponseAsync(order));
            }
            return responses;
        }

        public async Task<List<OrderResponse>> GetOrdersByBuyerId(int buyerId)
        {
            var orders = await _orderRepository.GetOrdersByBuyerId(buyerId);
            if (orders == null || orders.Count == 0)
            {
                _logger.LogInformation("No orders found for BuyerId: {BuyerId}", buyerId);
                return new List<OrderResponse>();
            }

            var responses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                responses.Add(await MapToResponseAsync(order));
            }
            return responses;
        }

        public async Task<List<OrderResponse>> GetOrdersBySellerId(int sellerId)
        {
            var orders = await _orderRepository.GetOrdersBySellerId(sellerId);
            if (orders == null || orders.Count == 0)
            {
                _logger.LogInformation("No orders found for SellerId: {SellerId}", sellerId);
                return new List<OrderResponse>();
            }

            var responses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                responses.Add(await MapToResponseAsync(order));
            }
            return responses;
        }

        public async Task UpdateOrder(int orderId, OrderUpdateRequest request)
        {
            var existingOrder = await _orderRepository.GetOrderById(orderId);
            if (existingOrder == null)
            {
                _logger.LogWarning("Attempted to update non-existing order (ID: {OrderId})", orderId);
                throw new KeyNotFoundException("Order not found.");
            }

            if (request.OrderStatus != null && request.OrderStatus.Length > 50)
            {
                _logger.LogWarning("Order status too long for update (ID: {OrderId})", orderId);
                throw new ArgumentException("Order status is too long.");
            }

            if (!string.IsNullOrWhiteSpace(request.OrderStatus))
            {
                var statusState = request.OrderStatus.ToUpper() switch
                {
                    "PENDING" => OrderStatus.Pending,
                    "COMPLETED" => OrderStatus.Completed,
                    "CANCELLED" => OrderStatus.Cancelled,
                    _ => throw new ArgumentException("Invalid order status value.")
                };
                existingOrder.Status = statusState;
            }

            await _orderRepository.UpdateOrder(existingOrder);
            _logger.LogInformation("Order updated successfully (ID: {OrderId})", orderId);
        }

        private async Task<OrderResponse> MapToResponseAsync(Order order)
        {
            // Fetch related entities
            var listing = await _listingRepository.GetByIdAsync(order.ListingId);
            var buyer = await _memberRepository.GetByIdAsync(order.BuyerId);
            var seller = await _memberRepository.GetByIdAsync(order.SellerId);

            return new OrderResponse
            {
                OrderId = order.OrderId,
                Listing = listing != null ? new ListingInfoDto
                {
                    ListingId = listing.ListingId,
                    Title = listing.Title,
                    Description = listing.Description,
                    Price = listing.Price
                } : new ListingInfoDto { ListingId = order.ListingId },
                Buyer = buyer != null ? new MemberInfoDto
                {
                    MemberId = buyer.MemberId,
                    DisplayName = buyer.DisplayName,
                    Email = buyer.Email,
                    Phone = buyer.Phone,
                } : new MemberInfoDto { MemberId = order.BuyerId },
                Seller = seller != null ? new MemberInfoDto
                {
                    MemberId = seller.MemberId,
                    DisplayName = seller.DisplayName,
                    Email = seller.Email,
                    Phone = seller.Phone,
                } : new MemberInfoDto { MemberId = order.SellerId },
                OrderAmount = order.OrderAmount,
                OrderStatus = order.Status.ToString(),
                CreatedAt = order.CreatedAt
            };
        }
    }
}