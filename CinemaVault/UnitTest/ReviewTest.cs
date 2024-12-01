using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class ReviewTest
    {
        [TestMethod]
        public void ReviewConstructor_ShouldInitializeProperties()
        {
            // Arrange
            int expectedReviewId = 1;
            int expectedContentId = 101;
            string[] genrePreferences = { "Action", "Drama" };
            User expectedUser = new User(1, "testUser", "password123", "test@domain.com", "Test", "User", "Test description", genrePreferences, true);
            string expectedComment = "This is a test review";
            DateTime expectedReviewDate = DateTime.Now;
            bool expectedIsFlagged = false;

            // Act
            Review review = new Review(expectedReviewId, expectedContentId, expectedUser, expectedComment, expectedReviewDate, expectedIsFlagged);

            // Assert
            Assert.AreEqual(expectedReviewId, review.ReviewId, "ReviewId property did not return the expected value.");
            Assert.AreEqual(expectedContentId, review.ContentId, "ContentId property did not return the expected value.");
            Assert.AreEqual(expectedUser, review.User, "User property did not return the expected value.");
            Assert.AreEqual(expectedComment, review.Comment, "Comment property did not return the expected value.");
            Assert.AreEqual(expectedReviewDate, review.ReviewDate, "ReviewDate property did not return the expected value.");
            Assert.AreEqual(expectedIsFlagged, review.IsFlagged, "IsFlagged property did not return the expected value.");
        }

        [TestMethod]
        public void Review_IsFlagged_ShouldReturnTrueWhenFlagged()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(2, "userTest", "password456", "email@domain.com", "Jane", "Doe", "User description", genrePreferences, false);
            Review review = new Review(2, 202, user, "Review text", DateTime.Now, true);

            // Act
            bool isFlagged = review.IsFlagged;

            // Assert
            Assert.IsTrue(isFlagged, "IsFlagged property did not return true as expected.");
        }

        [TestMethod]
        public void Review_IsFlagged_ShouldReturnFalseWhenNotFlagged()
        {
            // Arrange
            string[] genrePreferences = { "Horror", "Thriller" };
            User user = new User(3, "userTest2", "password789", "email2@domain.com", "John", "Doe", "Another user description", genrePreferences, true);
            Review review = new Review(3, 203, user, "Another review text", DateTime.Now, false);

            // Act
            bool isFlagged = review.IsFlagged;

            // Assert
            Assert.IsFalse(isFlagged, "IsFlagged property did not return false as expected.");
        }
    }
}
