using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using LogicLayer;
using DataLayer;
using DTOs;
using DataLayer.Entitys;
using System.Text;
using System.Security.Cryptography;

namespace CinemaVaultWeb.Pages
{
    public class SignupModel : PageModel
    {
        private UserManager userManager;
        private WatchlistManager watchlistManager;
        public SignupModel(UserManager userManager, WatchlistManager watchlistManager)
        {
            this.userManager = userManager;
            this.watchlistManager = watchlistManager;
            SignupDTO = new SignupDTO();
        }
        [BindProperty]
        public SignupDTO SignupDTO { get; set; }
        

        public async Task<IActionResult> OnPost()
        {
            ModelState.Remove(SignupDTO.Message);
            if (!ModelState.IsValid) return Page();
            if (verifyData()!)
            {
                User loggedInUser = null;
                try
                {
                    userManager.AddUser(new User(0, SignupDTO.Username, HashPassword(SignupDTO.Password), SignupDTO.Email, SignupDTO.Firstname, SignupDTO.Lastname, SignupDTO.Description, null, false));
                    loggedInUser = this.userManager.Login(this.SignupDTO.Username, this.SignupDTO.Password);
                }
                catch (Exception ex)
                {
                    return Redirect("/Login");
                }

               

                watchlistManager.AddWatchlist(loggedInUser.Id);

                if (loggedInUser != null)
                {
                    var claims = new List<Claim>(){
                    new Claim(ClaimTypes.Email, loggedInUser.Email),
                    new Claim(ClaimTypes.Sid, loggedInUser.Id.ToString()),
                };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    
                    return Redirect("/Index");

                }

                SignupDTO.Message = "Login failed! Username or password is incorrect!";
                return Page();
            }
            SignupDTO.Message = "Username already taken";
            return Page();
           
        }
        public void OnGet()
        {
        }

        private string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();

            byte[] hashedBytes = sha256
                .ComputeHash(Encoding.UTF8.GetBytes(password));

            string hashedPassword = BitConverter
                .ToString(hashedBytes)
                .Replace("-", "")
                .ToLower();

            return hashedPassword;
        }

        private bool verifyData()
        {
           string[] userNames = userManager.GetAllUserNames();
           foreach (string userName in userNames)
           {
                if(userName == SignupDTO.Username)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
