using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DevOpsReviewA6.Pages
{
    public class EconomyModel : PageModel
    {
        // Average Gross Sales for a Culver's restaurant
        public decimal AverageGrossSales { get; } = 4140000m;

        public void OnGet()
        {
        }
    }
}
