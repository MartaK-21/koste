
using EShop.Application;

namespace EShop.Application.Tests
{
    public class UnitTest1
    {
        private readonly CardValidator validator = new CardValidator();

        // TEST 1 - Poprawny numer karty
        [Fact]
        public void ValidateCard_ValidNumber_ReturnsTrue()
        {
            string cardNumber = "4532015112830366";

            bool result = validator.ValidateCard(cardNumber);

            Assert.True(result);
        }

        // TEST 2 - Niepoprawny numer karty
        [Fact]
        public void ValidateCard_InvalidNumber_ReturnsFalse()
        {
            string cardNumber = "1234567890123456";

            bool result = validator.ValidateCard(cardNumber);

            Assert.False(result);
        }

        // TEST 3 - Pusty numer karty
        [Fact]
        public void ValidateCard_EmptyNumber_ReturnsFalse()
        {
            string cardNumber = "";

            bool result = validator.ValidateCard(cardNumber);

            Assert.False(result);
        }

        // TESTY PARAMETRYZOWANE VALIDATECARD
        [Theory]
        [InlineData("4532015112830366", true)]
        [InlineData("4532 0151 1283 0366", true)]
        [InlineData("4532-0151-1283-0366", true)]
        [InlineData("1234567890123456", false)]
        [InlineData("123456789012", false)]
        [InlineData("12345678901234567890", false)]
        [InlineData("4532ABC5112830366", false)]
        [InlineData("", false)]
        [InlineData("   ", false)]
        public void ValidateCard_VariousNumbers_ReturnsExpectedResult(
            string cardNumber, bool expected)
        {
            bool result = validator.ValidateCard(cardNumber);

            Assert.Equal(expected, result);
        }

        // TESTY PARAMETRYZOWANE GETCARDTYPE
        [Theory]
        [InlineData("4532208021504434", "Visa")]
        [InlineData("5530016454538418", "MasterCard")]
        [InlineData("349779658312797", "American Express")]
        [InlineData("6011123456789012", "Discover")]
        [InlineData("3530111333300000", "JCB")]
        [InlineData("30569309025904", "Diners Club")]
        [InlineData("5012345678901234", "Maestro")]
        [InlineData("9999999999999999", "Unknown")]
        public void GetCardType_ValidPrefixes_ReturnsExpectedType(
            string cardNumber, string expected)
        {
            // Arrange

            // Act
            string result = validator.GetCardType(cardNumber);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
