# Sales Calculator

A C# application for calculating fruit shop orders across varying pricing models.

![Class Diagram](./ClassDiagram.png)

## Design Decisions
- **Decimal for Currency:** Used `decimal` rather than `double` or `float` across all prices and calculations to avoid binary floating-point rounding inaccuracies in financial math.
- **Separation of Concerns:** Separated domain models (`Fruit`, `OrderItem`), pricing algorithms (`IPricingStrategy` implementations), and order aggregation (`OrderService`) so each class has a single responsibility.
- **Domain Validation:** Enforced guard clauses in constructors and strategy methods (e.g., preventing negative weights/prices and preventing fractional quantities on per-unit items) to fail fast on invalid state.

## Design Pattern Used: Strategy Pattern
I implemented the **Strategy Pattern** via the `IPricingStrategy` interface (`PerUnitPricingStrategy`, `PerWeightPricingStrategy`, and `BulkDiscountWeightPricingStrategy`).
- **Why:** Pricing rules vary independently from the fruit itself. Using composition instead of inheritance avoids rigid class hierarchies (e.g., `DiscountedWeightedFruit` vs. `StandardWeightedFruit`) and adheres to the **Open/Closed Principle**. A fruit's pricing rule can even be swapped dynamically at runtime (such as applying a seasonal discount) without changing the `Fruit` or `OrderService` classes.

## Generic design considerations
- The system is designed to be easily extensible. 
- The use of interfaces and abstract classes allows for new pricing strategies and product types to be added with minimal changes to existing code. 
- The generic design allows for flexibility in handling different types of products and pricing models, making it adaptable to future requirements.
- eg. the `BaseProduct` class can be extended to create new product types, and the `IPricingStrategy` interface can be implemented to create new pricing strategies.
- eg. the `OrderService` class has a generic method (`AddItem<TProduct>`) for adding order items which can accommodate different product types.

## Extending the System
- **Adding a New Fruit:** Instantiate `new Fruit("Mango", 1.50m, new PerUnitPricingStrategy())`—no code changes required.
- **Adding a New Pricing Model (e.g., "Buy 2 Get 1 Free"):** Create a new class implementing `IPricingStrategy` and pass it into the `Fruit` constructor.
- **Adding Order-Wide Promotions (e.g., Loyalty Pricing):** Introduce an `IOrderDiscountStrategy` interface.
- **Adding a New Product Type (e.g., Vegetables):** Extend `BaseProduct` to create a new product class, and implement the appropriate pricing strategy.

## Running the Application

1. Clone the repository.
2. Open the solution in Visual Studio or your preferred IDE.
3. Build the solution to restore dependencies.
4. Run the application. You will be prompted to enter fruit orders in the console.
5. Follow the on-screen instructions to complete your order.

![POS Screenshot](./POS.png)