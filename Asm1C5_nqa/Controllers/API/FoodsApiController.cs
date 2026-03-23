using Asm1C5_nqa.Models.DTOs;
using Asm1C5_nqa.Services;
using Microsoft.AspNetCore.Mvc;

namespace Asm1C5_nqa.Controllers.API
{
    [ApiController]
    [Route("api/foods")]
    public class FoodsApiController : ControllerBase
    {
        private readonly IFoodService _foodService;

        public FoodsApiController(IFoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] int? categoryId)
        {
            var query = _foodService.GetAll();

            if (categoryId.HasValue)
            {
                query = query.Where(f => f.Category.CategoryID == categoryId.Value);
            }

            var foods = query.Select(f => new FoodDto
            {
                FoodItemID = f.FoodItemID,
                Name = f.Name,
                Price = f.Price,
                ImagePath = f.ImagePath,
                CategoryId = f.Category.CategoryID,
                CategoryName = f.Category.Name
            });

            return Ok(foods);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var food = _foodService.GetById(id);

            if (food == null)
                return NotFound(new { message = "Food not found" });

            var dto = new FoodDto
            {
                FoodItemID = food.FoodItemID,
                Name = food.Name,
                Price = food.Price,
                ImagePath = food.ImagePath,
                CategoryId = food.Category.CategoryID,
                CategoryName = food.Category.Name
            };

            return Ok(dto);
        }

        [HttpGet("test-error")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult TestError()
        {
            throw new Exception("Test lỗi hệ thống");
        }
    }
}
