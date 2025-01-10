using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IContentDbHelper
    {
        public void AddContent(Content content);
        public void RemoveContent(Content content);
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons);
        public Content GetContent(int id);
        public Content[] SearchContent(string query, int pageNumber, int pageSize);
        public Content[] GetAllContent();
        public string[] GetAllGenres();
    }
}
