using Asm1C5_nqa.Models;
using Asm1C5_nqa.Models.DTOs;

namespace Asm1C5_nqa.Services.APIservices
{
    public interface IOrderApiService
    {
        int CreateOrder(int userId);
        Order GetOrderDetails(int orderId);
        List<Order> GetOrderHistory(int userId);
        void CancelOrder(int orderId);
    }
}
