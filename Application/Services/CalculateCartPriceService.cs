using Domain.Entities;
using Domain.Services;

namespace Application.Services
{
    public class CalculateCartPriceService
    {
        private readonly CartPricingService _pricing;

        public CalculateCartPriceService(CartPricingService pricing)
        {
            _pricing = pricing;
        }

        public decimal Calculate(Cart cart)
        {
            return _pricing.ComputePrice(cart);
        }
    }
}
