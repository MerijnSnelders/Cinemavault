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
    }
}
