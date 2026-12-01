using OriginEnergy.BusinessLogic.Strategies;
using System;

namespace OriginEnergy.BusinessLogic.Models;

public abstract class BaseProduct
{
    public string Name { get; }
    public decimal BasePrice { get; }
    public IPricingStrategy PricingStrategy { get; }

    protected BaseProduct(string name, decimal basePrice, IPricingStrategy pricingStrategy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative.", nameof(basePrice));

        Name = name;
        BasePrice = basePrice;
        PricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
    }

    public virtual decimal CalculateCost(decimal quantityOrWeight)
    {
        return PricingStrategy.CalculatePrice(BasePrice, quantityOrWeight);
    }
}