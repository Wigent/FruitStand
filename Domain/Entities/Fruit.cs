namespace Domain.Entities
{
    public class Fruit
    {
        public string Name { get; }
        public decimal BasePrice { get; }
        public Unit Unit { get; }
        public Fruit(string name, decimal basePrice, Unit unit)
        {
            Name = name;
            BasePrice = basePrice;
            Unit = unit;
        }
    }

    public enum Unit
    {
        Kg,
        Item
    }
}
