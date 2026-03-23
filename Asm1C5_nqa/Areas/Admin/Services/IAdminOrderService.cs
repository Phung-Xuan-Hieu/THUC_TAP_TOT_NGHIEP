using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Areas.Admin.Services
{
    public interface IAdminOrderService
    {
        List<Order> GetAllOrders();
        Order GetOrderById(int id);
        void CancelOrder(int orderId);
        void UpdateNextStatus(int orderId);
    }
}
