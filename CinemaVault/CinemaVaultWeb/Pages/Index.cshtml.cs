using DataLayer;
using DataLayer.Entitys;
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
        private List<Content> contents;

        public IndexModel(ILogger<IndexModel> logger, ContentManager contentManager)
        {
            _logger = logger;
            this.contentManager = contentManager;
            contents = new List<Content>();
        }

        public Content[] Contents { get { return contents.ToArray(); } }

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
                contents = contentManager.GetAllContent().ToList();
                return Page();
            }
            return Redirect("/Login");
        }
    }
}
