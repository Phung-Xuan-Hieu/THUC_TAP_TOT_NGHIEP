using Asm1C5_nqa.Models.DTOs;
using Asm1C5_nqa.Models.Responses;
using Asm1C5_nqa.Services;
using Microsoft.AspNetCore.Mvc;

namespace Asm1C5_nqa.Controllers.API
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesApiController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesApiController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _categoryService.GetAll()
                .Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryID,
                    Name = c.Name
                });

            return Ok(new ApiResponse<IEnumerable<CategoryDto>>(
                200,
                "Lấy danh sách category thành công",
                categories
            ));
        }
    }
}