using System.Net.Http.Headers;

namespace Asm1C5_nqa.Services.LoginServices
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GetProducts()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWToken");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("https://localhost:xxxx/api/products");

            return await response.Content.ReadAsStringAsync();
        }
    }
}
