using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public class Review
    {
        private int reviewId;
        private string comment;
        private DateTime reviewDate;
        private int contentId;
        private int userId;
        
        public Review(int reviewID, string comment, DateTime reviewDate, int contentId, int userId) 
        {
            this.reviewId = reviewID;
            this.comment = comment;
            this.reviewDate = reviewDate;
            this.contentId = contentId;
            this.userId = userId;
        }
        public int ReviewId { get {  return reviewId; } }
    }
}
