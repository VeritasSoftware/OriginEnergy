using System;

namespace OriginEnergy.BusinessLogic.Strategies;

public class PerWeightPricingStrategy : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, decimal weightInKg)
    {
        if (weightInKg < 0)
            throw new ArgumentException("Weight cannot be negative.", nameof(weightInKg));

        return basePrice * weightInKg;
    }
}