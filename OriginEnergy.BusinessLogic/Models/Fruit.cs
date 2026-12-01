using OriginEnergy.BusinessLogic.Strategies;

namespace OriginEnergy.BusinessLogic.Models;

public class Fruit : BaseProduct
{
    public Fruit(string name, decimal basePrice, IPricingStrategy pricingStrategy) : base(name, basePrice, pricingStrategy)
    {        
    }
}