using DataLayer.Entitys;

namespace DataLayer
{
    public class ContentDbHelper : IContentDbHelper
    {
        public ContentDbHelper() { }
        public void AddContent(Content content)
        {

        }
        public void RemoveContent(Content content)
        {

        }
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate)
        {

        }
        public Content GetContent(int id)
        {

            return null;
        }
        public Content[] SearchContent(string query)
        {
            return null;
        }
    }
}
