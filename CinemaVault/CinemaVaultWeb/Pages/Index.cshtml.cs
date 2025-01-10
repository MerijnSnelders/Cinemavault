using DataLayer;
using DataLayer.Entitys;
using DTOs;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private ContentManager contentManager;
        private IRecommendationSystem recommendationSystem;
        private UserManager userManager;
        private WatchlistManager watchlistManager;

        public IndexModel(ILogger<IndexModel> logger, ContentManager contentManager, WatchlistManager watchlistManager, UserManager userManager)
        {
            _logger = logger;
            this.contentManager = contentManager;
            this.userManager = userManager;
            this.watchlistManager = watchlistManager;
            IndexDTO = new IndexDTO();
        }
        // Switch states
        [BindProperty]
        public bool UserSwitch { get; set; }

        [BindProperty]
        public bool GenreSwitch { get; set; }
        public IndexDTO IndexDTO { get; set; }

        public IActionResult OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                Content[] contents = new Content[0];
                IndexDTO.Contents = contents;
                // algorithm
                if (UserSwitch && GenreSwitch)
                {
                    IRecommendationSystem[] recommendationSystems =
                    [
                        new UserRecommendation(userManager, contentManager, watchlistManager),
                        new GenreRecommendation(userManager, contentManager),
                    ];
                    IRecommendationSystem recommendationSystem = new MixerRecommendation(recommendationSystems);
                    IndexDTO.Contents = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                }
                else if (UserSwitch && GenreSwitch == false)
                {
                    IRecommendationSystem[] recommendationSystems =
                    [
                        new UserRecommendation(userManager, contentManager, watchlistManager),
                    ];
                    IRecommendationSystem recommendationSystem = new MixerRecommendation(recommendationSystems);
                    IndexDTO.Contents = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                    // recommendationSystem = new UserRecommendation(userManager, contentManager, watchlistManager);
                    // IndexDTO.Contents = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                }
                else if(UserSwitch == false && GenreSwitch)
                {
                    IRecommendationSystem[] recommendationSystems =
                            [
                                new GenreRecommendation(userManager, contentManager),
                    ];
                    IRecommendationSystem recommendationSystem = new MixerRecommendation(recommendationSystems);
                    IndexDTO.Contents = recommendationSystem.RecommendContent(int.Parse(identity.Value));
                }
                if(IndexDTO.Contents.Count() == 0)
                {
                    if (UserSwitch && !GenreSwitch)
                    {
                        UserSwitch = false;
                        GenreSwitch = true;
                        return OnGet();
                    }
                    else if(GenreSwitch && !UserSwitch) 
                    {
                        return Page();
                    }
                    UserSwitch = true;
                    GenreSwitch = false;
                    return OnGet();
                }
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost()
        {

            // Redirect to GET for further processing
            return OnGet();
        }
    }
} 
