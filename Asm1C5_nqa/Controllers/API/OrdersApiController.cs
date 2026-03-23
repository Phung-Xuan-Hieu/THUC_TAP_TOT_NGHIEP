using Asm1C5_nqa.Models.DTOs;
using Asm1C5_nqa.Models.Responses;
using Asm1C5_nqa.Services.APIservices;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Asm1C5_nqa.Controllers.API
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersApiController : ControllerBase
    {
        private readonly IOrderApiService _orderService;

        public OrdersApiController(IOrderApiService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromQuery] int userId)
        {
            var orderId = _orderService.CreateOrder(userId);

            return Ok(new ApiResponse<int>(
                200,
                "Tạo đơn hàng thành công",
                orderId
            ));
        }


        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = _orderService.GetOrderDetails(id);

            var result = new OrderDto
            {
                OrderID = order.OrderID,
                CreatedAt = order.OrderTime,
                TotalAmount = order.TotalAmount,
                Items = order.OrderDetails.Select(od =>
                {
                    string name = "";

                    if (od.FoodItemID != null)
                        name = od.FoodItem.Name;
                    else if (od.ComboID != null)
                        name = od.Combo.Name;

                    return new OrderDetailDto
                    {
                        FoodItemID = od.FoodItemID,
                        ComboID = od.ComboID,
                        FoodName = name,
                        Price = od.Price,
                        Quantity = od.Quantity
                    };
                }).ToList()
            };

            return Ok(new ApiResponse<OrderDto>(
                200,
                "Lấy chi tiết đơn hàng thành công",
                result
            ));
        }

        [HttpGet("history/{userId}")]
        public IActionResult GetOrderHistory(int userId)
        {
            var orders = _orderService.GetOrderHistory(userId)
                .Select(o => new OrderDto
                {
                    OrderID = o.OrderID,
                    CreatedAt = o.OrderTime,
                    TotalAmount = o.TotalAmount,
                    Items = o.OrderDetails.Select(od =>
                    {
                        string name = od.FoodItemID != null
                            ? od.FoodItem.Name
                            : od.Combo.Name;

                        return new OrderDetailDto
                        {
                            FoodItemID = od.FoodItemID,
                            ComboID = od.ComboID,
                            FoodName = name,
                            Price = od.Price,
                            Quantity = od.Quantity
                        };
                    }).ToList()
                }).ToList();

            return Ok(new ApiResponse<List<OrderDto>>(
                200,
                "Lấy lịch sử đơn hàng thành công",
                orders
            ));
        }
    }
}
