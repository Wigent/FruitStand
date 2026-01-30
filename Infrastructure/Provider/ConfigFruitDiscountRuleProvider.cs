using Domain.Interfaces;
using Domain.ValueObjects;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Provider
{
    public class ConfigFruitDiscountRuleProvider
        : IFruitDiscountRuleProvider
    {
        private readonly IReadOnlyList<FruitBulkDiscountRule> _rules;

        public ConfigFruitDiscountRuleProvider(
            IConfiguration config)
        {
            _rules = config
                .GetSection("Pricing:BulkDiscounts")
                .Get<List<FruitBulkDiscountRule>>()!;
        }

        public IReadOnlyList<FruitBulkDiscountRule> GetBulkDiscountRules()
            => _rules;
    }
}
