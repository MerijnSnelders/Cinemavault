using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DataLayer.Entitys
{
    public class Review
    {
        private int reviewId;
        private string comment;
        private DateTime reviewDate;
        private int contentId;
        private int userId;
        
        public Review(int reviewID, int contentId, int userId, string comment, DateTime reviewDate) 
        {
            this.reviewId = reviewID;
            this.comment = comment;
            this.reviewDate = reviewDate;
            this.contentId = contentId;
            this.userId = userId;
        }
        public int ReviewId { get {  return reviewId; } }
        public int ContentId {  get { return contentId; } }
        public int UserId { get { return userId; } }
        public string Comment { get { return comment; } }
        public DateTime ReviewDate { get {  return reviewDate; }
    }
    }
}
