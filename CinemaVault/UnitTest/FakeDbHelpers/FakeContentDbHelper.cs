using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class FakeContentDbHelper : IContentDbHelper
    {
        private List<Content> contents;
        private List<string> genres;
        public FakeContentDbHelper()
        {
            contents = new List<Content>();
            genres = new List<string>
            {
                "Drama",
                "Action"
            };
        }

        public void AddContent(Content content)
        {
            contents.Add(content);
        }

        public void RemoveContent(Content content)
        {
            contents.Remove(content);
        }

        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            for (int i = 0; i < contents.Count; i++)
            {
                if (contents[i].ContentId == id)
                {
                    if (IsMovie)
                    {
                        Movie updatedMovie = new Movie(id, title, description, genre, releaseDate, director, duration);
                        contents[i] = updatedMovie;
                    }
                    else
                    {
                        Serie updatedSerie = new Serie(id, title, description, genre, releaseDate, seasons, episodes);
                        contents[i] = updatedSerie;
                    }
                    break;
                }
            }
        }

        public Content GetContent(int id)
        {
            foreach (var content in contents)
            {
                if (content.ContentId == id)
                {
                    return content;
                }
            }
            return null;
        }

        public Content[] SearchContent(string query, int pageNumber, int pageSize)
        {
            List<Content> result = new List<Content>();
            foreach (var content in contents)
            {
                if (content.Title.Contains(query) || content.Description.Contains(query))
                {
                    result.Add(content);
                }
            }
            return result.ToArray();
        }

        public Content[] GetAllContent()
        {
            return contents.ToArray();
        }
        public string[] GetAllGenres()
        {
            return genres.ToArray();
        }
    }
}
