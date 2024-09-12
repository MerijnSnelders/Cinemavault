using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public class Movie : Content
    {
        private string director;
        private float duration;
        public Movie(int contentId, string title, string description, string genre, DateTime releaseDate, string director, float duration) :
            base(contentId, title, description, genre, releaseDate)
        { 
            this.director = director;
            this.duration = duration;
        }
        public string Director { get { return director; } } 
        public float Duration { get { return duration; } }
    }
}
