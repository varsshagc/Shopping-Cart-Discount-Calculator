
using Xunit;
using ShoppingApp;
using System;

namespace Module8_UnitTesting
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();
         
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }
         
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }
         
        [Fact]
        public void CalculateFinalPrice_WithDiscountAbove100_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }
    }
}
