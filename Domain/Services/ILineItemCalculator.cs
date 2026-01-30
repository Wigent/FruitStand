using Domain.ValueObjects;

namespace Domain.Services
{
    public interface ILineItemCalculator
    {
        decimal Price(CartItem item);
    }
}
