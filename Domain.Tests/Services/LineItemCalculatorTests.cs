using Domain.Entities;
using Domain.Interfaces;
using Domain.Pricing;
using Domain.Services;
using Domain.ValueObjects;
using Moq;

namespace Domain.Tests.Services
{
    public class LineItemCalculatorTests
    {
        /// <summary>
        /// Tests the mapping of fruit/base price and calculator results.
        /// </summary>
        [Fact]
        public void Price_GetsFruitFromCatalogue_AndCalculatesPrice()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2m, Unit.Kg);

            var catalogue = new Mock<IFruitCatalogue>();
            catalogue.Setup(c => c.Get("Apple"))
                     .Returns(fruit);

            var calculator = new Mock<IPriceCalculator>();
            calculator.Setup(c => c.Calculate(fruit, 3))
                      .Returns(6m);

            var sut = new LineItemCalculator(catalogue.Object, calculator.Object);

            var item = new CartItem("Apple", 3);

            // Act
            var result = sut.Price(item);

            // Assert
            // Calculate the price and quantity.
            Assert.Equal(6m, result);

            // Confirms that the fruit name is fetched and not any other fruit or has not fetched anything at all.
            catalogue.Verify(c => c.Get("Apple"), Times.Once);


        }

        /// <summary>
        /// Tests a fruit that does not exist in the catalogue.
        /// </summary>
        [Fact]
        public void Price_WhenFruitNotInCatalogue_Throws()
        {
            // Arrange
            var catalogue = new Mock<IFruitCatalogue>();
            var calculator = new Mock<IPriceCalculator>();

            catalogue
                .Setup(c => c.Get("Dragonfruit"))
                .Throws(new KeyNotFoundException("Unknown fruit: Dragonfruit."));

            var lineItem = new LineItemCalculator(catalogue.Object, calculator.Object);

            var item = new CartItem("Dragonfruit", 2);

            // Act
            var exception = Assert.Throws<KeyNotFoundException>(() =>
                lineItem.Price(item));

            // Assert
            Assert.Equal("Unknown fruit: Dragonfruit.", exception.Message);

            // Ensure calculator was not called
            calculator.Verify(
                c => c.Calculate(It.IsAny<Fruit>(), It.IsAny<decimal>()),
                Times.Never);
        }
    }
}
