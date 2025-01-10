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
        private User user;
        private bool isFlagged;
        
        public Review(int reviewID, int contentId, User user, string comment, DateTime reviewDate, bool isFlagged) 
        {
            this.reviewId = reviewID;
            this.comment = comment;
            this.reviewDate = reviewDate;
            this.contentId = contentId;
            this.user = user;
            this.isFlagged = isFlagged;
        }
        public int ReviewId { get {  return reviewId; } }
        public int ContentId {  get { return contentId; } }
        public User User { get { return user; } }
        public string Comment { get { return comment; } }
        public DateTime ReviewDate { get {  return reviewDate; } }
        public bool IsFlagged { get {  return isFlagged; } }
        
    }
}
