using Domain.Entities;
using Domain.Services;
using Domain.ValueObjects;
using Moq;

namespace Domain.Tests.Services
{
    public class CartPricingServiceTests
    {
        /// <summary>
        /// Verifies the math for all items in the cart.
        /// </summary>
        [Fact]
        public void ComputePrice_SumsPricesOfAllItems()
        {
            // Arrange
            var calculator = new Mock<ILineItemCalculator>();

            // Mock the price of each fruit as $10 each
            calculator.Setup(c => c.Price(It.IsAny<CartItem>()))
                      .Returns(10m);

            var service = new CartPricingService(calculator.Object);

            var cart = new Cart(new[]
            {
                new CartItem("Apple", 1),
                new CartItem("Banana", 1),
                new CartItem("Cherry", 1)
            });

            // Act
            var result = service.ComputePrice(cart);

            // Assert
            Assert.Equal(30m, result);
        }

        /// <summary>
        /// Verifies that an empty cart would return 0 sum.
        /// Domain rule.
        /// </summary>
        [Fact]
        public void ComputePrice_EmptyCart_ReturnsZero()
        {
            // Arrange
            var calculator = new Mock<ILineItemCalculator>();
            var service = new CartPricingService(calculator.Object);

            var cart = new Cart(Array.Empty<CartItem>());

            // Act
            var result = service.ComputePrice(cart);

            // Assert
            Assert.Equal(0m, result);
        }
    }
}