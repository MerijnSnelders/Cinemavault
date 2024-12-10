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
                    SearchDTO.contents = contentManager.SearchContent(string.Empty);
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
                allFoundContent = contentManager.GetAllContent();
                if(allFoundContent == null)
                {
                    return Page();
                }
            }
            else
            {
                try
                {
                    allFoundContent = contentManager.SearchContent(SearchDTO.Query);
                }
                catch(Exception ex)
                {
                    return Page();
                }
				
			}	
            foreach(Content content in allFoundContent)
            {
                if (SearchDTO.IsLongForm)
                {
                    if (content.IsLongForm())
                    {
                        remainingContent.Add(content);
                    }    
                }
                else if(SearchDTO.IsShortForm)
                {
                    if (content.IsShortForm())
                    {
                        remainingContent.Add(content);
                    }
                }
            }
            SearchDTO.contents = remainingContent.ToArray();
            return Page();
        }
    }
}
