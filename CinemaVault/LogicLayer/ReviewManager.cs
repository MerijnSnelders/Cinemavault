using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class ReviewManager
    {
        private IReviewDbHelper reviewDbHelper;
        public ReviewManager(IReviewDbHelper reviewDbHelper) 
        {
            this.reviewDbHelper = reviewDbHelper;
        }
        public void AddReview(Review review)
        {
            reviewDbHelper.AddReview(review);
        }
        public void RemoveReview(Review review)
        {
            reviewDbHelper.RemoveReview(review);
        }
        public void UpdateReview(int reviewId, string comment)
        {
            reviewDbHelper.UpdateReview(reviewId, comment);
        }
        public Review[] GetReviewsByContentId(int contentId)
        {
            return reviewDbHelper.GetReviewsByContentId(contentId);
        }
        public Review[] GetReviewsByUserId(int userId)
        {
            return reviewDbHelper.GetReviewsByUserId(userId);
		}
        public void FlagReview(Review review)
        {
            reviewDbHelper.FlagReview(review);
        }


    }
}
