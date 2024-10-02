using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IReviewDbHelper
    {
        public void AddReview(Review review);
        public void RemoveReview(Review review);
        public void UpdateReview(int reviewId, string comment);
        public Review[] GetReviewsByContentId(int contentId);
        public Review[] GetReviewsByUserId(int userId);
        public void FlagReview(Review review);


    }
}
