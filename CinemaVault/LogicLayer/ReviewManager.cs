using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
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
            if (review == null)
            {
                throw new ArgumentNullException("content can't be null");
            }
            ReviewCheck(review.ReviewId, review.ContentId, review.User, review.Comment, review.ReviewDate, review.IsFlagged);
            reviewDbHelper.AddReview(review);
        }
        public void RemoveReview(Review review) 
        {
            if (review == null)
            {
                throw new ArgumentNullException("content can't be null");
            }
            ReviewCheck(review.ReviewId, review.ContentId, review.User, review.Comment, review.ReviewDate, review.IsFlagged);
            reviewDbHelper.RemoveReview(review);
        }
        public void UpdateReview(int reviewId, string comment)
        {
            if(reviewId <= 0)
            {
                throw new ArgumentOutOfRangeException("reviewId cant be lower or equal to zero");
            }
            if(comment == null || comment == string.Empty)
            {
                throw new ArgumentNullException("comment can't be null");
            }
            if(comment.Length > 500) 
            {
                throw new ArgumentOutOfRangeException("comment lenght is to long");
            }
            reviewDbHelper.UpdateReview(reviewId, comment);
        }
        public Review[] GetReviewsByContentId(int contentId)
        {
            if (contentId <= 0)
            {
                throw new ArgumentOutOfRangeException("contentId cant be lower or equal to zero");
            }
            return reviewDbHelper.GetReviewsByContentId(contentId);
        }
        public Review[] GetReviewsByUserId(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException("userId cant be lower or equal to zero");
            }
            return reviewDbHelper.GetReviewsByUserId(userId);
		}
        public void FlagReview(Review review)
        {
            if (review == null)
            {
                throw new ArgumentNullException("content can't be null");
            }
            ReviewCheck(review.ReviewId, review.ContentId, review.User, review.Comment, review.ReviewDate, review.IsFlagged);
            reviewDbHelper.FlagReview(review);
        }
        public void ReviewCheck(int reviewID, int contentId, User user, string comment, DateTime reviewDate, bool isFlagged)
        {
            if (user == null)
            {
                throw new ArgumentNullException("No user added to review");
            }
            if (comment == string.Empty)
            {
                throw new ArgumentNullException("comment can't be null");
            }
            if (comment.Length > 500)
            {
                throw new ArgumentOutOfRangeException("comment lenght is to long");
            }
            if (reviewDate < DateTime.MinValue)
            {
                throw new ArgumentOutOfRangeException("review date need to be higher");
            }
            if (reviewDate > DateTime.MaxValue)
            {
                throw new ArgumentOutOfRangeException("review date need to be lower");
            }
            if (isFlagged == null) 
            {
                throw new ArgumentNullException("is flagged cannot bve null");
            }
        }
    }
}
