using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IContentManager
    {
        public void AddContent(Content content);
        public void RemoveContent(Content content);
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate);
        public Content GetContent(int id);
        public Content[] SearchContent(string query);
        public Content[] GetAllContent();
    }
}
