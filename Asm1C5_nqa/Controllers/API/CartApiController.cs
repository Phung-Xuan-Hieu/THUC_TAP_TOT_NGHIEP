using Asm1C5_nqa.Models.DTOs;
using Asm1C5_nqa.Models.Request;
using Asm1C5_nqa.Models.Responses;
using Asm1C5_nqa.Services;
using Asm1C5_nqa.Services.APIservices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Asm1C5_nqa.Controllers.API
{
    [ApiController]
    [Route("api/cart")]
    public class CartApiController : ControllerBase
    {
        private readonly ICartApiService _cartService;

        public CartApiController(ICartApiService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add")]
        public IActionResult AddToCart([FromBody] AddToCartRequestcs req)
        {
            _cartService.AddToCart(req.UserId, req.FoodId, req.Quantity);

            return Ok(new ApiResponse<string>(
                200,
                "Thêm vào giỏ hàng thành công",
                null
            ));
        }

        [Authorize]
        [HttpGet("{userId}")]
        public IActionResult GetCart(int userId)
        {
            var cart = _cartService.GetByUserID(userId);

            if (cart == null)
            {
                throw new KeyNotFoundException("Không tìm thấy giỏ hàng");
            }

            var result = new CartDto
            {
                CartId = cart.CartID,
                UserId = cart.UserID,
                Items = cart.CartItems.Select(ci => new CartItemDto
                {
                    CartItemId = ci.CartItemID,
                    FoodItemID = ci.FoodItemID,
                    ComboID = ci.ComboID,
                    Name = ci.FoodItemID != null
                        ? ci.FoodItem.Name
                        : ci.Combo.Name,
                    Price = ci.Price,
                    Quantity = ci.Quantity
                }).ToList()
            };

            return Ok(new ApiResponse<CartDto>(
                200,
                "Lấy giỏ hàng thành công",
                result
            ));
        }

        [Authorize(Roles = "admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok("Bạn là admin 😎");
        }

        [Authorize(Roles = "customer")]
        [HttpGet("customer-only")]
        public IActionResult CustomerOnly()
        {
            return Ok("Bạn là customer 🛒");
        }
    }
}
