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

        public void AddContent(Content content)
        {
            if(content == null)
            {
                throw new ArgumentNullException("content can't be null");
            }
            try
            {
                Movie movie = (Movie)content;
                ContentCheck(content.Title, content.Description, content.Genre, content.ReleaseDate, true, movie.Director, movie.Duration, 1, 1);
            }
            catch (InvalidCastException) 
            {
                Serie serie = (Serie)content;
                ContentCheck(content.Title, content.Description, content.Genre, content.ReleaseDate, false, string.Empty, TimeSpan.MaxValue, serie.Episodes, serie.Seasons);
            }
            
            contentDbHelper.AddContent(content);
        }
        public void RemoveContent(Content content)
        {
            if (content == null)
            {
                throw new ArgumentNullException("content can't be null");
            }
            try
            {
                Movie movie = (Movie)content;
                ContentCheck(content.Title, content.Description, content.Genre, content.ReleaseDate, true, movie.Director, movie.Duration, 1, 1);
            }
            catch (InvalidCastException)
            {
                Serie serie = (Serie)content;
                ContentCheck(content.Title, content.Description, content.Genre, content.ReleaseDate, false, string.Empty, TimeSpan.MaxValue, serie.Episodes, serie.Seasons);
            }
            contentDbHelper.RemoveContent(content);
        }
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            ContentCheck(title, description, genre, releaseDate, IsMovie, director, duration, episodes, seasons);
            contentDbHelper.UpdateContent(id, title, description, genre, releaseDate, IsMovie, director, duration, episodes, seasons);
        }
        public Content GetContent(int id)
        {
            if(id == 0)
            {
                throw new ArgumentOutOfRangeException("Id can't be zero");
            }
            if(id < 0)
            {
                throw new ArgumentOutOfRangeException("Id can't be negetive");
            }
            return contentDbHelper.GetContent(id);
        }
        public Content[] SearchContent(string query, int pageNumber, int pageSize)
        {
            if(query == null)
            {
                throw new ArgumentNullException("query cant be null");
            }
            return contentDbHelper.SearchContent(query, pageNumber, pageSize);
        }
        public Content[] GetAllContent()
        {
            return contentDbHelper.GetAllContent();
        }

        public void ContentCheck(string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            if(title == string.Empty)
            {
                throw new ArgumentNullException("Title can't be null");
            }
            if(title.Length > 50)
            {
                throw new ArgumentOutOfRangeException("Title lenght cant be longer than 50 characters");
            }
            if (description == string.Empty)
            {
                throw new ArgumentNullException("Description can't be null");
            }
            if (description.Length > 2000)
            {
                throw new ArgumentOutOfRangeException("Description lenght cant be longer than 2000 characters");
            }
            if (genre == string.Empty)
            {
                throw new ArgumentNullException("Genre can't be null");
            }
            if (genre.Length > 50)
            {
                throw new ArgumentOutOfRangeException("Genre lenght cant be longer than 50 characters");
            }
            if(releaseDate < DateTime.MinValue)
            {
                throw new ArgumentOutOfRangeException("release date need to be higher");
            }
            if (releaseDate > DateTime.MaxValue)
            {
                throw new ArgumentOutOfRangeException("release date need to be lower");
            }
            if(IsMovie)
            {
                if (director == string.Empty)
                {
                    throw new ArgumentNullException("Director can't be null");
                }
                if (director.Length > 100)
                {
                    throw new ArgumentOutOfRangeException("Director lenght cant be longer than 100 characters");
                }
                if(duration < TimeSpan.Zero)
                {
                    throw new ArgumentOutOfRangeException("Duration can't be lower than zero");
                }
                if (duration > TimeSpan.MaxValue)
                {
                    throw new ArgumentOutOfRangeException("Duration needs to be lower");
                }
            }
            else
            {
                if (episodes == 0)
                {
                    throw new ArgumentOutOfRangeException("Episodes can't be zero");
                }
                if (episodes < 0)
                {
                    throw new ArgumentOutOfRangeException("Episodes can't be lower than zero");
                }
                if(seasons == 0)
                {
                    throw new ArgumentOutOfRangeException("Seasons can't be zero");
                }
                if (seasons < 0)
                {
                    throw new ArgumentOutOfRangeException("Seasons can't be lower than zero");
                }
            }
        }
        public string[] GetAllGenres()
        {
            return contentDbHelper.GetAllGenres();
        }
    }
}
