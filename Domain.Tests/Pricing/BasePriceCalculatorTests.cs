using Domain.Entities;
using Domain.Pricing;

namespace Domain.Tests.Pricing
{
    public class BasePriceCalculatorTests
    {
        /// <summary>
        /// Tests the core rule.
        /// </summary>
        [Fact]
        public void Calculate_MultipliesBasePriceByQuantity()
        {
            var fruit = new Fruit("Apple", basePrice: 2m, Unit.Kg);
            var calculator = new BasePriceCalculator();

            var result = calculator.Calculate(fruit, 3);

            Assert.Equal(6m, result);
        }

        /// <summary>
        /// Verifies that the Calculate method returns zero when the quantity is zero. There is no domain rule that zero is not allowed (at the moment).
        /// </summary>
        [Fact]
        public void Calculate_WithZeroQuantity_ReturnsZero()
        {
            var fruit = new Fruit("Apple", 2m, Unit.Kg);
            var calculator = new BasePriceCalculator();

            var result = calculator.Calculate(fruit, 0);

            Assert.Equal(0m, result);
        }
    }
}
