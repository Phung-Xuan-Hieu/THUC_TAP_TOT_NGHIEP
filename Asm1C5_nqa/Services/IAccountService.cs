using Asm1C5_nqa.Models;


namespace Asm1C5_nqa.Services
{
    public interface IAccountService
    {
        bool Login(string username, string password);
        bool Register(User registerUser);
        void CreateCartForUser(int userId);
        User GetByUsername(string username);
        string GetToken(string username, string password);
        void Update(User user);
    }
}
