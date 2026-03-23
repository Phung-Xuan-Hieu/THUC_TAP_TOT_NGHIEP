using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models;
using Asm1C5_nqa.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Asm1C5_nqa.Services.APIservices
{
    public class OrderApiService : IOrderApiService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderApiService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int CreateOrder(int userId)
        {
            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.FoodItem)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Combo)
                .FirstOrDefault(c => c.UserID == userId);

            //Console.WriteLine($"Cart null? {cart == null}");
            //Console.WriteLine($"CartItems count: {cart?.CartItems.Count}");

            if (cart == null || cart.CartItems.Count == 0)
                throw new InvalidOperationException("Your cart is empty.");

            var order = new Order
            {
                UserID = userId,
                OrderTime = DateTime.Now,
                Status = OrderStatus.Pending,
                TotalAmount = cart.CartItems.Sum(i => i.Price * i.Quantity),
                OrderDetails = cart.CartItems.Select(ci => new OrderDetail
                {
                    FoodItemID = ci.FoodItemID,
                    ComboID = ci.ComboID,
                    Quantity = ci.Quantity,
                    Price = ci.Price
                }).ToList()
            };

            _dbContext.Orders.Add(order);

            _dbContext.CartItems.RemoveRange(cart.CartItems);
            _dbContext.SaveChanges();

            return order.OrderID;
        }

        public Order GetOrderDetails(int orderId)
        {
            var order = _dbContext.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.FoodItem)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Combo)
                .FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            return order;
        }

        public List<Order> GetOrderHistory(int userId)
        {
            return _dbContext.Orders
            .Include(o => o.OrderDetails)
            .Where(o => o.UserID == userId)
            .OrderByDescending(o => o.OrderTime)
            .ToList();
        }

        public void CancelOrder(int orderId)
        {
            var order = _dbContext.Orders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new InvalidOperationException("Only pending orders can be cancelled.");
            }

            order.Status = OrderStatus.Cancelled;
            _dbContext.SaveChanges();
        }
    }
}
