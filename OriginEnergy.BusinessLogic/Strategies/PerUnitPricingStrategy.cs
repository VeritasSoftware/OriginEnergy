using System;

namespace OriginEnergy.BusinessLogic.Strategies;

public class PerUnitPricingStrategy : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, decimal quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));

        if (quantity % 1 != 0)
            throw new ArgumentException("Per-unit items must have a whole number quantity.", nameof(quantity));

        return basePrice * quantity;
    }
}