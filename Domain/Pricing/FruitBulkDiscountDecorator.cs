using Domain.Entities;
using Domain.Interfaces;

namespace Domain.Pricing
{
    public class FruitBulkDiscountDecorator : PriceCalculatorDecorator
    {
        private readonly IFruitDiscountRuleProvider _ruleProvider;

        public FruitBulkDiscountDecorator(
            IPriceCalculator inner,
            IFruitDiscountRuleProvider ruleProvider)
            : base(inner)
        {
            _ruleProvider = ruleProvider;
        }

        public override decimal Calculate(Fruit fruit, decimal quantity)
        {
            var price = base.Calculate(fruit, quantity);

            var rule = _ruleProvider
                .GetBulkDiscountRules()
                .FirstOrDefault(r =>
                    r.FruitName.Equals(fruit.Name,
                        StringComparison.OrdinalIgnoreCase)
                    && quantity >= r.MinQuantity);

            return rule == null
                ? price
                : price * (1 - rule.DiscountPercent);
        }
    }
}
