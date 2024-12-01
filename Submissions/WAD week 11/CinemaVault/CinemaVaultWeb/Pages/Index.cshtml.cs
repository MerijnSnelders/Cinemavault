using DataLayer;
using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private ContentManager contentManager;
        private RecommendationSystem recommendationSystem;

        public IndexModel(ILogger<IndexModel> logger, ContentManager contentManager, RecommendationSystem recommendationSystem)
        {
            _logger = logger;
            this.contentManager = contentManager;
            IndexDTO = new IndexDTO();
            this.recommendationSystem = recommendationSystem;
        }

        public IndexDTO IndexDTO { get; set; }

        public async Task<IActionResult> OnPost()
        {
            return null;
        }

        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                // algorithm
                IRecommendationSystem recommendationSystem = new GenreRecommendation(new UserManager(new UserDbHelper()), contentManager);
                var i = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                recommendationSystem = new UserRecommendation(new UserManager(new UserDbHelper()), contentManager, new WatchlistManager(new WatchlistDbHelper(new ContentDbHelper(new MovieDbHelper(), new SerieDbHelper()))));
                var j = recommendationSystem.RecommendContent(int.Parse(identity.Value));

                recommendationSystem.sRecommendContent(int.Parse(identity.Value));

                foreach(var item in i)
                {
                    foreach(var item2 in j)
                    {
                        if(item2.ContentId == item.ContentId)
                        {

                        }
                    }
                }
                IndexDTO.Contents = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                if(IndexDTO.Contents.Count() == 0)
                {
                    //IndexDTO.Contents = recommendationSystem.GetMostedLikedContent();
                }
                return Page();
            }
            return Redirect("/Login");
        }
    }
} 
