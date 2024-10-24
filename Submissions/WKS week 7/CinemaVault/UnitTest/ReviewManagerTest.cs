using DataLayer.Entitys;
using DataLayer;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class ReviewManagerTest
    {
        private IReviewDbHelper fakeReviewDbHelper;
        private ReviewManager reviewManager;

        [TestInitialize]
        public void Setup()
        {
            fakeReviewDbHelper = new FakeReviewDbHelper();
            reviewManager = new ReviewManager(fakeReviewDbHelper);
        }

        [TestMethod]
        public void AddReview_ShouldAddReview()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description");
            Review review = new Review(1, 1, user, "Great movie!", DateTime.Now, false);

            // Act
            reviewManager.AddReview(review);

            // Assert
            Review[] reviews = fakeReviewDbHelper.GetReviewsByContentId(1);
            Assert.AreEqual(1, reviews.Length);
            Assert.AreEqual(review, reviews[0]);
        }

        [TestMethod]
        public void RemoveReview_ShouldRemoveReview()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description");
            Review review = new Review(1, 1, user, "Great movie!", DateTime.Now, false);
            reviewManager.AddReview(review);

            // Act
            reviewManager.RemoveReview(review);

            // Assert
            Review[] reviews = fakeReviewDbHelper.GetReviewsByContentId(1);
            Assert.AreEqual(0, reviews.Length);
        }

        [TestMethod]
        public void UpdateReview_ShouldUpdateReview()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description");
            Review review = new Review(1, 1, user, "Great movie!", DateTime.Now, false);
            reviewManager.AddReview(review);

            // Act
            reviewManager.UpdateReview(1, "Amazing movie!");

            // Assert
            Review[] reviews = fakeReviewDbHelper.GetReviewsByContentId(1);
            Assert.AreEqual("Amazing movie!", reviews[0].Comment);
        }

        [TestMethod]
        public void GetReviewsByContentId_ShouldReturnReviews()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description");
            Review review1 = new Review(1, 1, user, "Great movie!", DateTime.Now, false);
            Review review2 = new Review(2, 1, user, "Not bad.", DateTime.Now, false);
            reviewManager.AddReview(review1);
            reviewManager.AddReview(review2);

            // Act
            Review[] reviews = reviewManager.GetReviewsByContentId(1);

            // Assert
            Assert.AreEqual(2, reviews.Length);
            Assert.AreEqual(review1, reviews[0]);
            Assert.AreEqual(review2, reviews[1]);
        }

        [TestMethod]
        public void FlagReview_ShouldFlagReview()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description");
            Review review = new Review(1, 1, user, "Great movie!", DateTime.Now, false);
            reviewManager.AddReview(review);

            // Act
            reviewManager.FlagReview(review);

            // Assert
            Review[] reviews = fakeReviewDbHelper.GetReviewsByContentId(1);
            Assert.IsTrue(reviews[0].IsFlagged);
        }
    }
}
