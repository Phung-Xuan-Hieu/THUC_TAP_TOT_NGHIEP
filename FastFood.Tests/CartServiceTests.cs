using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models;
using Asm1C5_nqa.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CartServiceTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void AddToCart_ShouldIncreaseQuantity_WhenItemExists()
    {
        var context = GetDbContext();

        var cart = new Cart
        {
            CartID = 1,
            UserID = 1,
            CartItems = new List<CartItem>()
        };

        var food = new FoodItem
        {
            FoodItemID = 1,
            Name = "Burger",
            Price = 50000,
            ImagePath = "burger.png"
        };

        context.Carts.Add(cart);
        context.FoodItems.Add(food);
        context.SaveChanges();

        var service = new CartService(context);

        service.AddToCart(1, 1, 1);
        service.AddToCart(1, 1, 1);

        var item = context.CartItems.First();

        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public void AddToCart_ShouldThrow_WhenCartNotFound()
    {
        var context = GetDbContext();

        var food = new FoodItem
        {
            FoodItemID = 1,
            Name = "Burger",
            Price = 50000,
            ImagePath = "burger.png"
        };

        context.FoodItems.Add(food);
        context.SaveChanges();

        var service = new CartService(context);

        Assert.Throws<KeyNotFoundException>(() =>
        {
            service.AddToCart(1, 1, 1);
        });
    }

    [Fact]
    public void GetByUserID_ShouldReturnCart()
    {
        var context = GetDbContext();

        var cart = new Cart
        {
            CartID = 1,
            UserID = 1,
            CartItems = new List<CartItem>()
        };

        context.Carts.Add(cart);
        context.SaveChanges();

        var service = new CartService(context);

        var result = service.GetByUserID(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.UserID);
    }

    [Fact]
    public void RemoveCartItem_ShouldRemoveItem()
    {
        var context = GetDbContext();

        var cartItem = new CartItem
        {
            CartItemID = 1,
            Quantity = 1,
            Price = 50000
        };

        context.CartItems.Add(cartItem);
        context.SaveChanges();

        var service = new CartService(context);

        service.RemoveCartItem(1);

        var result = context.CartItems.FirstOrDefault();

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCartItemQuantity_ShouldUpdateQuantity()
    {
        var context = GetDbContext();

        var food = new FoodItem
        {
            FoodItemID = 1,
            Name = "Burger",
            Price = 50000,
            ImagePath = "burger.png"
        };

        var cartItem = new CartItem
        {
            CartItemID = 1,
            FoodItemID = 1,
            Quantity = 1,
            Price = 50000,
            FoodItem = food
        };

        context.FoodItems.Add(food);
        context.CartItems.Add(cartItem);
        context.SaveChanges();

        var service = new CartService(context);

        service.UpdateCartItemQuantity(1, 3);

        var result = context.CartItems.First();

        Assert.Equal(3, result.Quantity);
    }
}