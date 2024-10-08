using DataLayer;
using DataLayer.Entitys;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace CinemaVaultWeb.Pages
{
    public class SearchModel : PageModel
    {
        private ContentManager contentManager;
        public SearchModel(ContentManager contentManager)
        {
            this.contentManager = contentManager;
        }
        [BindProperty]
        public string Query { get; set; }
        [BindProperty]
        public bool IsLongForm { get; set; }
        [BindProperty]
        public bool IsShortForm { get; set; }
        public Content[] contents { get; set; }
        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                contents = contentManager.SearchContent(string.Empty);
                return Page();
            }
            return Redirect("/Login");
        }
        public void OnPost()
        {
            List<Content> remainingContent = new List<Content>();
            Content[] allFoundContent = contentManager.SearchContent(Query);
            foreach(Content content in allFoundContent)
            {
                if (IsLongForm)
                {
                    if (content.IsLongForm())
                    {
                        remainingContent.Add(content);
                    }    
                }
                else if(IsShortForm)
                {
                    if (content.IsShortForm())
                    {
                        remainingContent.Add(content);
                    }
                }
            }
            contents = remainingContent.ToArray();
        }
    }
}
