using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Services.JwtService
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
