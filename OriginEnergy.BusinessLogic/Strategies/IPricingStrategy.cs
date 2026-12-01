namespace OriginEnergy.BusinessLogic.Strategies;

public interface IPricingStrategy
{
    decimal CalculatePrice(decimal basePrice, decimal quantityOrWeight);
}