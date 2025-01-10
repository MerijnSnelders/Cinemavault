using DataLayer;
using LogicLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using DTOs;
using DataLayer.Entitys;

namespace CinemaVaultWeb.Pages
{
    public class LoginModel : PageModel
    {
        private UserManager userManager;

        public LoginModel(UserManager userManager)
        {
            this.userManager = userManager; //new UserManager(new UserDbHelper());
            LoginDTO = new LoginDTO();
        }
        [BindProperty]
        public LoginDTO LoginDTO { get; set; } = null!;
        
        public async Task<IActionResult> OnPost()
        {
            ModelState.Remove(LoginDTO.Message);
            if (!ModelState.IsValid) return Page();

            User loggedInUser = null;
            try
            {
                loggedInUser = this.userManager.Login(this.LoginDTO.Username, this.LoginDTO.Password);
            }
            catch (Exception ex)
            {
                Redirect("/Login");
            }


            if (loggedInUser != null)
            {
                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Email, loggedInUser.Email),
                    new Claim(ClaimTypes.Sid, loggedInUser.Id.ToString()),
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return Redirect("/Index");

            }

            LoginDTO.Message = "Login failed! Username or password is incorrect!";
            return Page();
        }
        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                return Redirect("/Index");
            }
            return Page();
        }
    }
}
