using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models;
using Asm1C5_nqa.Models.DTOs;
using System.Text.Json;

namespace Asm1C5_nqa.Services.APIservices
{
    public class CartApiService : ICartApiService
    {
        private readonly ApplicationDbContext _dbContext;
        public CartApiService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddComboToCart(int userId, int comboId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0.");

            var userCart = _dbContext.Carts
                .FirstOrDefault(c => c.UserID == userId);

            if (userCart == null)
            {
                userCart = new Cart { UserID = userId };
                _dbContext.Carts.Add(userCart);
                _dbContext.SaveChanges();
            }

            var combo = _dbContext.Combos.Find(comboId);
            if (combo == null)
                throw new ArgumentException("Combo not found.");

            var cartItem = _dbContext.CartItems
                .FirstOrDefault(ci => ci.CartID == userCart.CartID &&
                                      ci.ComboID == comboId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
                cartItem.Price = combo.Price;
            }
            else
            {
                _dbContext.CartItems.Add(new CartItem
                {
                    CartID = userCart.CartID,
                    ComboID = comboId,
                    Quantity = quantity,
                    Price = combo.Price
                });
            }

            _dbContext.SaveChanges();
        }

        public void AddToCart(int userId, int foodItemId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            var cart = _dbContext.Carts
                .FirstOrDefault(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart { UserID = userId };
                _dbContext.Carts.Add(cart);
                _dbContext.SaveChanges(); // để có CartID
            }

            var foodItem = _dbContext.FoodItems.Find(foodItemId);
            if (foodItem == null)
                throw new ArgumentException("Food item not found");

            var cartItem = _dbContext.CartItems
                .FirstOrDefault(ci =>
                    ci.CartID == cart.CartID &&
                    ci.FoodItemID == foodItemId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
                cartItem.Price = foodItem.Price;
            }
            else
            {
                _dbContext.CartItems.Add(new CartItem
                {
                    CartID = cart.CartID,
                    FoodItemID = foodItemId,
                    Quantity = quantity,
                    Price = foodItem.Price
                });
            }

            _dbContext.SaveChanges();
        }




        public Cart GetByUserID(int id)
        {
            return _dbContext.Carts.FirstOrDefault(c => c.UserID == id);
        }

        public void RemoveCartItem(int cartItemId)
        {
            var cartItem = _dbContext.CartItems.FirstOrDefault(ci => ci.CartItemID == cartItemId);

            if (cartItem == null)
            {
                throw new KeyNotFoundException("Cart item not found.");
            }

            _dbContext.CartItems.Remove(cartItem);
            _dbContext.SaveChanges();
        }

        public void UpdateCartItemQuantity(int cartItemId, int quantity)
        {
            var cartItem = _dbContext.CartItems
                .FirstOrDefault(ci => ci.CartItemID == cartItemId);

            if (cartItem == null)
            {
                throw new KeyNotFoundException("Cart item not found.");
            }

            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than 0.");
            }

            cartItem.Quantity = quantity;

            if (cartItem.FoodItemID != null)
            {
                cartItem.Price = cartItem.FoodItem.Price;
            }
            else if (cartItem.ComboID != null)
            {
                cartItem.Price = cartItem.Combo.Price;
            }

            _dbContext.SaveChanges();
        }
    }
}
