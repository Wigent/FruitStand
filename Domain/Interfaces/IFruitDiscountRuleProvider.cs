using Domain.ValueObjects;

namespace Domain.Interfaces
{
    public interface IFruitDiscountRuleProvider
    {
        IReadOnlyList<FruitBulkDiscountRule> GetBulkDiscountRules();
    }
}
