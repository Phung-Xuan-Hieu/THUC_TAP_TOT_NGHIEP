using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Areas.Admin.Services
{
    public interface IAdminAccountService
    {
        List<User> GetAllUsers();
        User GetUserById(int id);
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(int id);
        void ActiveUser(int id);
    }
}
