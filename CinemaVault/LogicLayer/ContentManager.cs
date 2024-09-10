using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class ContentManager : IContentManager
    {
        private readonly IContentDbHelper contentDbHelper;
        public ContentManager(IContentDbHelper contentDbHelper) 
        {
            this.contentDbHelper = contentDbHelper;
        }

        public void AddContent(Content content)
        {
            //contentDbHelper.AddContent(content);
        }
        public void RemoveContent(Content content)
        {
            //contentDbHelper.RemoveContent(content)
        }
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate)
        {
            //contentDbHelper.UpdateContent(id, title, description, genre, releaseDate);
        }
        public Content GetContent(int id)
        {
            return null;//contentDbHelper.GetContent(id);
        }
        public Content[] SearchContent(string query)
        {
            return null;//contentDbHelper.SearchContent(query);
        }
    }
}
