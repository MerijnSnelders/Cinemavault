using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IMovieDbHelper
    {
        public void AddMovie(Movie movie, int contentId);
        public void DeleteMovie(Movie movie);
        public List<string> GetMovie(int id);
        public void UpdateMovie(int contentId, string Director, TimeSpan Duration);

    }
}
