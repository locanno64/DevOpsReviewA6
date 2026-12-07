using Xunit;
using DevOpsReviewA6.Pages;

namespace NickCervantesTest.Tests
{
    public class MarketOpUnitTest
    {
        [Fact]
        public void TestUpdated()
        {

            MarketOpModel page = new MarketOpModel();

            var result = page.marketLastUpdated;

            Assert.Equal(System.DateTime.Today.Year, result);
        }
    }
}