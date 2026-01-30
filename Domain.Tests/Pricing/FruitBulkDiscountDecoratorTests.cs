using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using Moq;

namespace Domain.Pricing
{
    public class FruitBulkDiscountDecoratorTests
    {
        /// <summary>
        /// Confirms that the added rule (min 5kg) is applied as a discount to the item price. Pretend that the item price is $100 and did not come from any computation.
        /// </summary>
        [Fact]
        public void Calculate_WhenBulkRuleMatches_AppliesDiscount()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2m, Unit.Kg);

            var inner = new Mock<IPriceCalculator>();
            inner.Setup(c => c.Calculate(fruit, 10))
                 .Returns(100m);

            var rules = new[]
            {
                new FruitBulkDiscountRule(
                    FruitName: "Apple",
                    MinQuantity: 5,
                    DiscountPercent: 0.2m) // 20%
            };

            var ruleProvider = new Mock<IFruitDiscountRuleProvider>();
            ruleProvider.Setup(r => r.GetBulkDiscountRules())
                        .Returns(rules);

            var discDecorator = new FruitBulkDiscountDecorator(inner.Object, ruleProvider.Object);

            // Act
            var result = discDecorator.Calculate(fruit, 10);

            // Assert
            Assert.Equal(80m, result); // 100 * (1 - 0.2)
        }

        /// <summary>
        /// Verifies that no discount is applied since Apple has no bulk discount rule. Item price is $60, therefore, we should get a calculation of $60.
        /// </summary>
        [Fact]
        public void Calculate_WhenNoRuleMatches_ReturnsBasePrice()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2m, Unit.Kg);

            var inner = new Mock<IPriceCalculator>();
            inner.Setup(c => c.Calculate(fruit, 3))
                 .Returns(60m);

            var ruleProvider = new Mock<IFruitDiscountRuleProvider>();
            ruleProvider.Setup(r => r.GetBulkDiscountRules())
                        .Returns(Array.Empty<FruitBulkDiscountRule>());

            var sut = new FruitBulkDiscountDecorator(inner.Object, ruleProvider.Object);

            // Act
            var result = sut.Calculate(fruit, 3);

            // Assert
            Assert.Equal(60m, result);
        }

        /// <summary>
        /// Confirms that the ordered quantity does not meet the minimum requirement of the discount.
        /// </summary>
        [Fact]
        public void Calculate_WhenQuantityBelowMinQuantity_DoesNotApplyDiscount()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2m, Unit.Kg);

            var inner = new Mock<IPriceCalculator>();
            inner.Setup(c => c.Calculate(fruit, 4))
                 .Returns(80m);

            var rules = new[]
            {
                new FruitBulkDiscountRule("Apple", MinQuantity: 5, DiscountPercent: 0.2m)
            };

            var ruleProvider = new Mock<IFruitDiscountRuleProvider>();
            ruleProvider.Setup(r => r.GetBulkDiscountRules())
                        .Returns(rules);

            var sut = new FruitBulkDiscountDecorator(inner.Object, ruleProvider.Object);

            // Act
            var result = sut.Calculate(fruit, 4);

            // Assert
            Assert.Equal(80m, result);
        }
    }
}
