using Xunit;
using DevOpsReviewA6.Pages;

namespace LouisCannonUnitTest
{
    public class EconomyTests
    {
        [Fact]
        public void AverageGrossSales_ShouldBe4140000()
        {
            // Arrange
            var model = new EconomyModel();

            // Act
            decimal result = model.AverageGrossSales;

            // Assert
            Assert.Equal(4140000m, result);
        }
    }
}