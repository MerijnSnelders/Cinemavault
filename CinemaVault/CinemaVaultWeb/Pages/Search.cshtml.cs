using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class SearchModel : PageModel
    {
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
