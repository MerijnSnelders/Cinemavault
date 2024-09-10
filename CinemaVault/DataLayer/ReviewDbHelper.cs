using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class ReviewDbHelper : IReviewDbHelper
    {
        public ReviewDbHelper() { }
        public void AddReview(Review review)
        {

        }
        public void RemoveReview(Review review)
        {

        }
        public void UpdateReview(int reviewId, string comment)
        {

        }
        public Review[] GetReviewaByContentId(int contentId)
        {
            return null;
        }
    }
}
