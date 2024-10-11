using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class FakeReviewDbHelper : IReviewDbHelper
    {
        private List<Review> reviews;

        public FakeReviewDbHelper()
        {
            reviews = new List<Review>();
        }

        public void AddReview(Review review)
        {
            reviews.Add(review);
        }

        public void RemoveReview(Review review)
        {
            reviews.Remove(review);
        }

        public void UpdateReview(int reviewId, string comment)
        {
            for (int i = 0; i < reviews.Count; i++)
            {
                if (reviews[i].ReviewId == reviewId)
                {             
                    Review updatedReview = new Review(
                        reviews[i].ReviewId,
                        reviews[i].ContentId,
                        reviews[i].User,
                        comment,
                        reviews[i].ReviewDate,
                        reviews[i].IsFlagged);

                    reviews[i] = updatedReview;
                    break;
                }
            }
        }

        public Review[] GetReviewsByContentId(int contentId)
        {
            List<Review> result = new List<Review>();
            foreach (var review in reviews)
            {
                if (review.ContentId == contentId)
                {
                    result.Add(review);
                }
            }
            return result.ToArray();
        }

        public Review[] GetReviewsByUserId(int userId)
        {
            List<Review> result = new List<Review>();
            foreach (var review in reviews)
            {
                if (review.User.Id == userId)
                {
                    result.Add(review);
                }
            }
            return result.ToArray();
        }

        public void FlagReview(Review review)
        {
            for (int i = 0; i < reviews.Count; i++)
            {
                if (reviews[i].ReviewId == review.ReviewId)
                {
                    Review flaggedReview = new Review(
                        reviews[i].ReviewId,
                        reviews[i].ContentId,
                        reviews[i].User,
                        reviews[i].Comment,
                        reviews[i].ReviewDate,
                        true);

                    reviews[i] = flaggedReview;
                    break;
                }
            }
        }
    }
}
