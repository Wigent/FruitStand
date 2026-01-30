using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Catalogue
{
    /// <summary>
    /// This mimics a database. The list below is the data for the kind of fruit, its base price and unit.
    /// </summary>
    public class InMemoryFruitCatalogue : IFruitCatalogue
    {
        private readonly Dictionary<string, Fruit> _fruits =
            new Dictionary<string, Fruit>(StringComparer.OrdinalIgnoreCase)
            {
                ["Apple"] = new Fruit("Apple", 2.00m, Unit.Kg),
                ["Banana"] = new Fruit("Banana", 0.30m, Unit.Item),
                ["Cherry"] = new Fruit("Cherry", 5.00m, Unit.Kg),
            };
        public Fruit Get(string name)
        {
            if (!_fruits.TryGetValue(name, out var fruit))
                throw new KeyNotFoundException($"Unknown fruit: {name}.");

            return fruit;
        }
    }
}
