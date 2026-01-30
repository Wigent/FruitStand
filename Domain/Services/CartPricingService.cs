using Domain.Entities;

namespace Domain.Services
{
    public class CartPricingService
    {
        private readonly ILineItemCalculator _lineItemCalculator;

        public CartPricingService(ILineItemCalculator lineItemCalculator)
        {
            _lineItemCalculator = lineItemCalculator;
        }

        public decimal ComputePrice(Cart cart)
        {
            return cart.Items.Sum(item => _lineItemCalculator.Price(item));
        }
    }
}
