using DataLayer;
using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Security.Principal;

namespace CinemaVaultWeb.Pages
{
    public class ContentModel : PageModel
    {
        private ContentManager contentManager;
        private ReviewManager reviewManager;
        private WatchlistManager watchlistManager;
        public ContentModel(ReviewManager reviewManager, ContentManager contentManager, WatchlistManager watchlistManager)
        {
            this.contentManager = contentManager;
            this.reviewManager = reviewManager;
            this.watchlistManager = watchlistManager;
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
                Content content = null;
                try
                {
                    content = contentManager.GetContent(id);
                }
                catch (Exception ex)
                {
                    return Redirect("/Login");
                }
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
                }
                contentDTO.IsAddedToWatchlist = watchlistManager.ContentIsAddedByUser(contentDTO.currrentUserId, id);
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost(int id, string action)
        {
            var identity = User.FindFirst(ClaimTypes.Sid);

			if (action == "Review")
            {
                string[] filler = [""];
                reviewManager.AddReview(new Review(0, id, new User(int.Parse(identity.Value), filler[0], filler[0], filler[0], filler[0], filler[0], filler[0], filler,false), contentDTO.Review, DateTime.Now, false));
            }
            else if (action == "Watchlist")
            {
				watchlistManager.AddContentToWatchlist(id, int.Parse(identity.Value));
            }
            else if(action == "RemoveFromWatchlist")
            {
                watchlistManager.RemoveContentFromWatchlist(int.Parse(identity.Value), id);
            }
            Content content = null;
            try
            {
                content = contentManager.GetContent(id);
            }
			catch (Exception ex)
            {
                return Redirect("/Login");
            }
			contentDTO.content = content;
			contentDTO.reviews = reviewManager.GetReviewsByContentId(id);
			contentDTO.HasReviews = true;
			contentDTO.Review = "";
			contentDTO.currrentUserId = int.Parse(identity.Value);
			if (contentDTO.reviews == null)
			{
				contentDTO.HasReviews = false;
				return Page();
			}
            contentDTO.IsAddedToWatchlist = watchlistManager.ContentIsAddedByUser(contentDTO.currrentUserId, id);
			return Page();
        }
    }
}
