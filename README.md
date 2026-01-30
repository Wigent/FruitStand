# Fruit Stand

A C#/.NET solution built with Clean Architecture to compute fruit order prices. It maintains a catalogue of fruits and their base prices while remaining extensible, allowing new fruit types and additional pricing strategies to be introduced.

## Architecture

The solution is structured into the following projects:

- **API** — ASP.NET Core Web API layer (controllers, middleware, composition root)
- **Application** — Application use case(s) and orchestration
- **Domain** — Core domain model and business rules
- **Infrastructure** — Technical implementations and external integrations (e.g., fruit catalogue)

Domain has no dependencies (domain-driven design). Application depends on Domain. Infrastructure depends on Domain (and Application). API wires everything together.

### Pricing Design

The pricing logic uses the Decorator pattern to allow pricing rules to be modified and extended.

The pricing starts at the base but is extended (i.e., discount) without modifying existing logic.  
Although the current implementation contains only one pricing rule, this design allows additional rules to be stacked-up in the future.

### Adding New Fruit

Records of fruits potentially are persisted in a storage system like a DB but to simulate it the fruits are stored in a dictionary in InMemoryFruitCatalogue.cs. A line can be added with the Fruit class: Name, BasePrice and Unit. For example:
```bash
["Apple"] = new Fruit("Apple", 2.00m, Unit.Kg)
```
### Adding New Discount/Pricing

To introduce a new pricing rule, create a new Decorator that extends PriceCalculatorDecorator and overrides the Calculate method.

The decorator is then integrated in Program.cs by wrapping the existing IPriceCalculator. This allows the new rule to be applied without modifying existing pricing logic.

Any fruit that is included in a discount should be added in appsettings.json with the corresponding logic (e.g., Cherry has a 10% discount for purchase of more than 2Kg).

## Running the API

1. Run:

```bash
dotnet build
dotnet run --project FruitStand
```
2. In your browser navigate to http://localhost:5177/swagger
3. Under the Fruit category click the 'Try it out' button.
4. Provide the fruits and quantity. For example:

```bash
{
  "items": [
    { "fruit": "Apple", "quantity": 2.5 },
    { "fruit": "Banana", "quantity": 1 },
    { "fruit": "Cherry", "quantity": 2 }
  ]
}
```
5. Click the Execute button. You would get the total price in the Response Body (e.g., 14.3).

