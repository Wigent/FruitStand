using Domain.Entities;

namespace Domain.Pricing
{
    public abstract class PriceCalculatorDecorator : IPriceCalculator
    {
        protected readonly IPriceCalculator _priceCalculator;

        protected PriceCalculatorDecorator(IPriceCalculator priceCalculator)
        {
            _priceCalculator = priceCalculator;
        }

        public virtual decimal Calculate(Fruit fruit, decimal quantity) => _priceCalculator.Calculate(fruit, quantity);
    }
}
