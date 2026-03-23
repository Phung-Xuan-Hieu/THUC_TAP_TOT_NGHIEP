using Asm1C5_nqa.Context;
using Asm1C5_nqa.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class OrderServiceTests
{
    [Fact]
    public void CreateOrder_ShouldThrow_WhenCartEmpty()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "OrderTestDb")
            .Options;

        var context = new ApplicationDbContext(options);

        var orderService = new OrderService(context);

        int userId = 1;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
        {
            orderService.CreateOrder(userId);
        });
    }
}