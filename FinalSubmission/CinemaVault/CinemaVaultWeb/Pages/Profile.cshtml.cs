using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Security.Principal;

namespace CinemaVaultWeb.Pages
{
    public class ProfileModel : PageModel
    {
        private UserManager userManager;
        private ContentManager contentManager;
        public ProfileModel(UserManager userManager, ContentManager contentManager) 
        {
            this.userManager = userManager;
            this.contentManager = contentManager;
            ProfileDTO = new ProfileDTO();
        }
        [BindProperty]
        public ProfileDTO ProfileDTO { get; set; }
        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                try
                {
                    ProfileDTO.user = userManager.GetUser(int.Parse(identity.Value));
                }
                catch(Exception ex) 
                {
                    return Redirect("/Login");
                }
                
                ProfileDTO.IsChecked = ProfileDTO.user.PreferencesEnabled;
                ProfileDTO.allGenres = contentManager.GetAllGenres(); //new[] { "Action", "Comedy", "Drama", "Sci-Fi" }; //should be db
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);           
            try
            {
                userManager.UpdatePreferences(int.Parse(identity.Value), ProfileDTO.IsChecked, ProfileDTO.SelectedGenres);
                ProfileDTO.user = userManager.GetUser(int.Parse(identity.Value));
            }
            catch (Exception ex)
            {
                return Redirect("/Login");
            }

            ProfileDTO.allGenres = contentManager.GetAllGenres();

            return Page();
        }
    }
}
