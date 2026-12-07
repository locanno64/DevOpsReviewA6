using Xunit;
using DevOpsReviewA6.Pages;

namespace NickCervantesTest.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void TestUpdated()
        {

            DemoRetailModel page = new DemoRetailModel();

            var result = page.Updated;

            Assert.Equal("Updated in 2026", result);
        }
    }
}