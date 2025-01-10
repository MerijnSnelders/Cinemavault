using DataLayer;
using DataLayer.Entitys;
using DTOs;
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
            SearchDTO = new SearchDTO();
        }
        [BindProperty]
        public SearchDTO SearchDTO { get; set; }
        public async Task<IActionResult> OnGet()
        {
            var identity = User.FindFirst(ClaimTypes.Sid);
            if (identity != null)
            {
                try
                {
                    SearchDTO.contents = contentManager.SearchContent(string.Empty, SearchDTO.PageNumber, SearchDTO.PageSize);
                }
                catch (Exception ex)
                {
                    return Redirect("/Login");
                }
                return Page();
            }
            return Redirect("/Login");
        }
        public async Task<IActionResult> OnPost()
        {
            List<Content> remainingContent = new List<Content>();
            Content[] allFoundContent;

            if (SearchDTO.Query == null)
            {
                SearchDTO.Query = string.Empty;
            }
            try
            {
                allFoundContent = contentManager.SearchContent(
                    SearchDTO.Query,
                    SearchDTO.PageNumber,
                    SearchDTO.PageSize);
            }
            catch (Exception ex)
            {
                return Page();
            }

            foreach (Content content in allFoundContent)
            {
                if (SearchDTO.IsLongForm && content.IsLongForm())
                {
                    remainingContent.Add(content);
                }
                else if (SearchDTO.IsShortForm && content.IsShortForm())
                {
                    remainingContent.Add(content);
                }
            }
            SearchDTO.contents = remainingContent.ToArray();
            return Page();
        }
    }
}
