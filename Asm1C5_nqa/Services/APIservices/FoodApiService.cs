using Asm1C5_nqa.Models;
using Asm1C5_nqa.Models.DTOs;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Asm1C5_nqa.Services.APIservices
{
    public class FoodApiService : IFoodApiService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FoodApiService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public IEnumerable<FoodItem> GetAll()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                var response = client.GetAsync("https://localhost:7146/api/foods").Result;

                if (!response.IsSuccessStatusCode)
                    return new List<FoodItem>();

                var json = response.Content.ReadAsStringAsync().Result;

                var foods = JsonSerializer.Deserialize<List<FoodDto>>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return foods.Select(f => new FoodItem
                {
                    FoodItemID = f.FoodItemID,
                    Name = f.Name,
                    Price = f.Price,
                    ImagePath = f.ImagePath,
                    CategoryID = f.CategoryId,
                    Category = new Category
                    {
                        Name = f.CategoryName
                    },
                    IsAvailable = true
                });
            }
        }

        public FoodItem GetById(int id)
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                var response = client.GetAsync($"https://localhost:7146/api/foods/{id}").Result;

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = response.Content.ReadAsStringAsync().Result;

                var food = JsonSerializer.Deserialize<FoodDto>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return new FoodItem
                {
                    FoodItemID = food.FoodItemID,
                    Name = food.Name,
                    Price = food.Price,
                    ImagePath = food.ImagePath,
                    CategoryID = food.CategoryId,
                    Category = new Category
                    {
                        Name = food.CategoryName
                    },
                    IsAvailable = true
                };
            }
        }
    }
}
