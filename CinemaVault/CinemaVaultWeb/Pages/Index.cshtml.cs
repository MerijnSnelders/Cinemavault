using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        public async Task<IActionResult> OnPost()
        {
            return null;
        }

        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                return Page();
            }
            return Redirect("/Login");
        }
    }
}
