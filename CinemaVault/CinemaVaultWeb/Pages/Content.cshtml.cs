using DataLayer;
using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class ContentModel : PageModel
    {
        private ContentManager contentManager;
        private ReviewManager reviewManager;
        public ContentModel()
        {
            contentManager = new ContentManager(new ContentDbHelper());
            reviewManager = new ReviewManager(new ReviewDbHelper());
            contentDTO = new ContentDTO();
        }
        public ContentDTO contentDTO { get; set; } = null!;
        [Required]
        public string Review {  get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                Content content = contentManager.GetContent(id);
                if (content == null)
                {
                    return Redirect("/Index");
                }
                contentDTO.content = content;
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost(int id)
        {
			var identity = User.FindFirst(ClaimTypes.Sid);
            reviewManager.AddReview(new Review(0, id, int.Parse(identity.Value), Review, DateTime.Now));
            return Page();
        }
    }
}
