using Domain.Interfaces;
using Domain.Pricing;
using Domain.ValueObjects;

namespace Domain.Services
{
    public class LineItemCalculator : ILineItemCalculator
    {
        private readonly IFruitCatalogue _catalogue;
        private readonly IPriceCalculator _calculator;

        public LineItemCalculator(IFruitCatalogue catalogue, IPriceCalculator calculator)
        {
            _catalogue = catalogue;
            _calculator = calculator;
        }

        public decimal Price(CartItem item)
        {
            var fruit = _catalogue.Get(item.FruitName);
            return _calculator.Calculate(fruit, item.Quantity);
        }
    }
}
