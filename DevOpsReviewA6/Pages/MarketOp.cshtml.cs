using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DevOpsReviewA6.Pages
{
    public class MarketOpModel : PageModel
    {
        public int marketLastUpdated { get; set; }

        public void OnGet()
        {
            marketLastUpdated = 2026;
        }
    }
}
