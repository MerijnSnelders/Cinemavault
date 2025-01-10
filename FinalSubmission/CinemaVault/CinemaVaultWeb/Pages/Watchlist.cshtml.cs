using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class WatchlistModel : PageModel
    {
        private WatchlistManager watchlistManager;
        private UserManager userManager;

        public WatchlistModel(WatchlistManager watchlistManager, UserManager userManager)
        {
            this.watchlistManager = watchlistManager;
            this.userManager = userManager;
            WatchlistDTO = new WatchlistDTO();
        }
        public WatchlistDTO WatchlistDTO { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                WatchlistDTO.Watchlist = watchlistManager.GetWatchlistForUser(int.Parse(identity.Value));
                return Page();  
            }
            return Redirect("/Login");
        }
    }
}
