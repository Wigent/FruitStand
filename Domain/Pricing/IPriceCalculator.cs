using Domain.Entities;

namespace Domain.Pricing
{
    public interface IPriceCalculator
    {
        decimal Calculate(Fruit fruit, decimal quantity);
    }
}
