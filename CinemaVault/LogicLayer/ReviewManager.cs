using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class ReviewManager : IReviewManager
    {
        private IReviewDbHelper reviewDbHelper;
        public ReviewManager(IReviewDbHelper reviewDbHelper) 
        {
            this.reviewDbHelper = reviewDbHelper;
        }
        public void AddReview(Review review)
        {
            //reviewDbHelper.AddReview(review)
        }
        public void RemoveReview(Review review)
        {
            //reviewDbHelper.RemoveReview(review);
        }
        public void UpdateReview(int reviewId, string comment)
        {
            //reviewDbHelper.UpdateReview(reviewId, comment);
        }
        public Review[] GetReviewaByContentId(int contentId)
        {
            return null;//reviewDbHelper.GetReviewaByContentId(contentId);
        }
    }
}
