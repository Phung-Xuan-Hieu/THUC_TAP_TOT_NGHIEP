using Asm1C5_nqa.Models;
using Asm1C5_nqa.Models.DTOs;

namespace Asm1C5_nqa.Services.APIservices
{
    public interface ICartApiService
    {
        Cart GetByUserID(int id);
        void AddToCart(int userId, int foodItemId, int quantity);
        void AddComboToCart(int userId, int comboId, int quantity);
        void RemoveCartItem(int cartItemId);
        void UpdateCartItemQuantity(int cartItemId, int quantity);
    }
}
