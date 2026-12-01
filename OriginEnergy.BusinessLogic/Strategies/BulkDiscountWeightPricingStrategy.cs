using System;

namespace OriginEnergy.BusinessLogic.Strategies;

public class BulkDiscountWeightPricingStrategy : IPricingStrategy
{
    private readonly decimal _discountThresholdKg;
    private readonly decimal _discountPercentage;

    public BulkDiscountWeightPricingStrategy(decimal discountThresholdKg, decimal discountPercentage)
    {
        if (discountThresholdKg < 0)
            throw new ArgumentException("Threshold cannot be negative.", nameof(discountThresholdKg));

        if (discountPercentage is < 0 or > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));

        _discountThresholdKg = discountThresholdKg;
        _discountPercentage = discountPercentage;
    }

    public decimal CalculatePrice(decimal basePrice, decimal weightInKg)
    {
        if (weightInKg < 0)
            throw new ArgumentException("Weight cannot be negative.", nameof(weightInKg));

        var rawTotal = basePrice * weightInKg;

        if (weightInKg > _discountThresholdKg)
        {
            return rawTotal * (1 - (_discountPercentage/100));
        }

        return rawTotal;
    }
}