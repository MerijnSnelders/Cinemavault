using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class ContentManager
    {
        private readonly IContentDbHelper contentDbHelper;
        public ContentManager(IContentDbHelper contentDbHelper)
        {
            this.contentDbHelper = contentDbHelper;
        }

        public bool AddContent(Content content)
        {
            try
            {
                contentDbHelper.AddContent(content);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }
        public bool RemoveContent(Content content)
        {
            try
            { 
                contentDbHelper.RemoveContent(content);
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            contentDbHelper.UpdateContent(id, title, description, genre, releaseDate, IsMovie, director, duration, episodes, seasons);
        }
        public Content GetContent(int id)
        {
            return contentDbHelper.GetContent(id);
        }
        public Content[] SearchContent(string query)
        {
            return contentDbHelper.SearchContent(query);
        }
        public Content[] GetAllContent()
        {
            try
            {
                return contentDbHelper.GetAllContent();
            }
            catch(Exception e)
            {
                return null;
            }
        }

        public bool ContentCheck(string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            if (title == string.Empty || title.Length > 50)
            {
                return false;
            }
            else if (description == string.Empty || description.Length > 2000)
            {
                return false;
            }
            else if (genre == string.Empty || genre.Length > 50)
            {
                return false;
            }
            else if (releaseDate < DateTime.MinValue ||  releaseDate > DateTime.MaxValue)
            {
                return false;
            }
            if(IsMovie)
            {
                if(director == string.Empty || director.Length > 100)
                {
                    return false;
                }
                else if (duration < TimeSpan.Zero || duration > TimeSpan.MaxValue)
                {
                    return false;
                }
            }
            else
            {
                if(episodes < 0)
                {
                    return false;
                }
                else if(seasons < 0)
                {
                    return false;
                }
            }
            return true;

        }
        public string[] GetAllGenres()
        {
            return contentDbHelper.GetAllGenres();
        }
    }
}
