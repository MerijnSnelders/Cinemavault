using DataLayer;
using DataLayer.Entitys;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection.Metadata;

namespace CinemaVaultWeb.Pages
{
    public class ContentModel : PageModel
    {
        private IContentManager contentManager;
        public ContentModel()
        {
            contentManager = new ContentManager(new ContentDbHelper());
        }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public void OnGet(int id)
        {
            Content content = contentManager.GetContent(id);
            Title = content.Title;
            Description = content.Description;
            Genre = content.Genre;
            ReleaseDate = content.ReleaseDate;
        }
    }
}
