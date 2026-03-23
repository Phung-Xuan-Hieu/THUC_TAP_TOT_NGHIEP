using Asm1C5_nqa.Models;


namespace Asm1C5_nqa.Services
{
    public interface IOrderService
    {
        int CreateOrder(int userId);
        Order GetOrderDetails(int orderId);
        List<Order> GetOrderHistory(int userId);
        void CancelOrder(int orderId);
    }
}
