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
            reviewManager = new ReviewManager(new ReviewDbHelper(new UserDbHelper()));
            contentDTO = new ContentDTO();
        }
		[BindProperty]
		public ContentDTO contentDTO { get; set; } = null!;

        public async Task<IActionResult> OnGet(int id)
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                contentDTO.currrentUserId = int.Parse(identity.Value);
                Content content = contentManager.GetContent(id);
                if (content == null)
                {
                    return Redirect("/Index");
                }
                contentDTO.content = content;
                contentDTO.reviews = reviewManager.GetReviewsByContentId(id);
				contentDTO.HasReviews = true;
				if (contentDTO.reviews.Count() == 0)
                {
                    contentDTO.HasReviews = false;
                    return Page();
                }
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost(int id)
        {
            string filler = "";
			var identity = User.FindFirst(ClaimTypes.Sid);
            reviewManager.AddReview(new Review(0, id, new User(int.Parse(identity.Value),filler,filler,filler,filler,filler,filler), contentDTO.Review, DateTime.Now, false));
			Content content = contentManager.GetContent(id);
			contentDTO.content = content;
			contentDTO.reviews = reviewManager.GetReviewsByContentId(id);
			contentDTO.HasReviews = true;
            contentDTO.Review = string.Empty;
			if (contentDTO.reviews == null)
			{
				contentDTO.HasReviews = false;
				return Page();
			}
			return Page();
        }
    }
}
