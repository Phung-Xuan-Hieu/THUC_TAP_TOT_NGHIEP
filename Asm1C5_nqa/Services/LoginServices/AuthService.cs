using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace Asm1C5_nqa.Services.LoginServices
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> Login(string username, string password)
        {
            var data = new
            {
                username = username,
                password = password
            };

            var json = JsonSerializer.Serialize(data);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7146/api/Auth/login", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(result);

            return doc.RootElement.GetProperty("token").GetString();
        }
    }
}
