using OriginEnergy.BusinessLogic.Strategies;

namespace OriginEnergy.BusinessLogic.Tests;

public class PricingStrategyTests
{
    [Fact]
    public void PerWeightPricingStrategy_ValidWeight_ReturnsExpectedPrice()
    {
        // Arrange
        var strategy = new PerWeightPricingStrategy();
        decimal basePrice = 2.00m;
        decimal weight = 2.5m;

        // Act
        decimal result = strategy.CalculatePrice(basePrice, weight);

        // Assert
        Assert.Equal(5.00m, result);
    }

    [Fact]
    public void PerUnitPricingStrategy_ValidWholeQuantity_ReturnsExpectedPrice()
    {
        // Arrange
        var strategy = new PerUnitPricingStrategy();
        decimal basePrice = 0.30m;
        decimal quantity = 5m;

        // Act
        decimal result = strategy.CalculatePrice(basePrice, quantity);

        // Assert
        Assert.Equal(1.50m, result);
    }

    [Fact]
    public void PerUnitPricingStrategy_FractionalQuantity_ThrowsArgumentException()
    {
        // Arrange
        var strategy = new PerUnitPricingStrategy();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => strategy.CalculatePrice(0.30m, 1.5m));
    }

    [Theory]
    [InlineData(1.5, 7.50)]  // Below 2kg threshold: no discount
    [InlineData(2.0, 10.00)] // Exactly at 2kg threshold ("more than 2kg" not met): no discount
    [InlineData(2.5, 11.25)] // Above 2kg threshold: 10% discount applied
    public void BulkDiscountWeightPricingStrategy_VariousWeights_AppliesDiscountOnlyAboveThreshold(
        decimal weight, decimal expectedTotal)
    {
        // Arrange
        var strategy = new BulkDiscountWeightPricingStrategy(discountThresholdKg: 2.0m, discountPercentage: 0.10m);
        decimal basePrice = 5.00m;

        // Act
        decimal result = strategy.CalculatePrice(basePrice, weight);

        // Assert
        Assert.Equal(expectedTotal, result);
    }
}