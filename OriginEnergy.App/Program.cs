using OriginEnergy.BusinessLogic.Models;
using OriginEnergy.BusinessLogic.Services;
using OriginEnergy.BusinessLogic.Strategies;

var apple = new Fruit("Apple", 2.00m, new PerWeightPricingStrategy());
var banana = new Fruit("Banana", 0.30m, new PerUnitPricingStrategy());
var cherry = new Fruit("Cherry", 5.00m, new BulkDiscountWeightPricingStrategy(discountThresholdKg: 2.0m, discountPercentage: 10m));

var order = new OrderService();
order.AddItem(apple, 1.5m);   // 1.5 kg * $2.00 = $3.00
order.AddItem(banana, 4);     // 4 items * $0.30 = $1.20
order.AddItem(cherry, 3.0m);  // 3.0 kg * $5.00 * 0.90 = $13.50

order.PrintReceipt();         // Total: $17.70
