using OriginEnergy.BusinessLogic.Models;
using OriginEnergy.BusinessLogic.Services;
using OriginEnergy.BusinessLogic.Strategies;

namespace OriginEnergy.BusinessLogic.Tests;

public class OrderServiceTests
{
    [Fact]
    public void CalculateTotal_MixedFruitOrder_ReturnsAccurateSum()
    {
        // Arrange
        var apple = new Fruit("Apple", 2.00m, new PerWeightPricingStrategy());
        var banana = new Fruit("Banana", 0.30m, new PerUnitPricingStrategy());
        var cherry = new Fruit("Cherry", 5.00m, new BulkDiscountWeightPricingStrategy(2.0m, 0.10m));

        var order = new OrderService();
        order.AddItem(apple, 1.5m);  // $3.00
        order.AddItem(banana, 4m);   // $1.20
        order.AddItem(cherry, 3.0m); // $13.50

        // Act
        decimal total = order.CalculateTotal();

        // Assert
        Assert.Equal(17.70m, total);
    }

    [Fact]
    public void CalculateTotal_EmptyOrder_ReturnsZero()
    {
        // Arrange
        var order = new OrderService();

        // Act
        decimal total = order.CalculateTotal();

        // Assert
        Assert.Equal(0.00m, total);
    }

    [Fact]
    public void AddItem_ZeroOrNegativeQuantity_ThrowsArgumentException()
    {
        // Arrange
        var apple = new Fruit("Apple", 2.00m, new PerWeightPricingStrategy());
        var order = new OrderService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => order.AddItem(apple, 0m));
        Assert.Throws<ArgumentException>(() => order.AddItem(apple, -1m));
    }
}