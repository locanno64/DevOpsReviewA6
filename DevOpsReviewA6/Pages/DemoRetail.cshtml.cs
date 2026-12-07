using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DevOpsReviewA6.Pages
{
    public class DemoRetailModel : PageModel
    {
        public string Updated { get; } = "Updated in 2026";
        public void OnGet()
        {
        }
    }
}
