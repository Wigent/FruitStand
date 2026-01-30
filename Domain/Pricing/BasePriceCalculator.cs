using Domain.Entities;

namespace Domain.Pricing
{
    public class BasePriceCalculator : IPriceCalculator
    {
        public decimal Calculate(Fruit fruit, decimal quantity) => fruit.BasePrice * quantity;
    }
}
