using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public abstract class Content
    {
        private int contentId;
        private string title;
        private string description;
        private string genre;
        private DateTime releaseDate;
        public Content(int contentId, string title, string description, string genre, DateTime releaseDate)
        {
            this.contentId = contentId;
            this.title = title;
            this.description = description;
            this.genre = genre;
            this.releaseDate = releaseDate;
        }

        public int ContentId { get { return contentId; } }
        public string Title { get { return title; } }
        public string Description { get { return description; } }
        public string Genre { get { return genre; } }
        public DateTime ReleaseDate { get { return releaseDate; } }

        public abstract bool IsLongForm();
        public abstract bool IsShortForm();
        public override bool Equals(object obj)
        {
            if (obj is Content other)
            {
                return this.ContentId == other.ContentId; // Comparison by ContentId
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ContentId.GetHashCode(); // Hash based on ContentId
        }

    }
}
