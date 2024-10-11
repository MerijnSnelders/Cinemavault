using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class ProfileModel : PageModel
    {
        private UserManager userManager;
        public ProfileModel(UserManager userManager) 
        {
            this.userManager = userManager;
            ProfileDTO = new ProfileDTO();
        }
        public ProfileDTO ProfileDTO { get; set; }
        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                ProfileDTO.user = userManager.GetUser(int.Parse(identity.Value));
                return Page();
            }
            return Redirect("/Login");
        }
    }
}
