using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public class Serie : Content
    {
        private int seasons;
        private int episodes;
        public Serie(int contentId, string title, string description, string genre, DateTime releaseDate, int seasons, int episodes) :
            base(contentId, title, description, genre, releaseDate)
        {
            this.seasons = seasons;
            this.episodes = episodes;
        }
        public int Seasons { get { return seasons; } }
        public int Episodes { get { return episodes; } }
    }
}
