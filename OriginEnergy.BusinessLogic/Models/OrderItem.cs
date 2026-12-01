using System;

namespace OriginEnergy.BusinessLogic.Models;

public class OrderItem
{
    public BaseProduct Product { get; }
    public decimal QuantityOrWeight { get; }

    public OrderItem(BaseProduct product, decimal quantityOrWeight)
    {
        if (quantityOrWeight <= 0)
            throw new ArgumentException("Quantity or weight must be greater than zero.", nameof(quantityOrWeight));

        Product = product ?? throw new ArgumentNullException(nameof(product));
        QuantityOrWeight = quantityOrWeight;
    }

    public decimal GetTotalCost() => Product.CalculateCost(QuantityOrWeight);
}