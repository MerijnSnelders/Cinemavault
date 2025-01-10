using DataLayer;
using DataLayer.Entitys;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.FakeDbHelpers;

namespace UnitTest
{
    [TestClass]
    public class UserRecommendationTest
    {
        
        private IRecommendationSystem recommendationSystem;
        private UserManager userManager;
        private ContentManager contentManager;
        private WatchlistManager watchlistManager;
        [TestInitialize]
        public void Setup()
        {
            userManager = new UserManager(new FakeUserDbHelper());
            contentManager = new ContentManager(new FakeContentDbHelper());
            watchlistManager = new WatchlistManager(new FakeWatchlistDbHelper());

            recommendationSystem = new UserRecommendation(userManager, contentManager, watchlistManager);

            // Set up mock data
            SetupMockData();
        }
        private void SetupMockData()
        {
            // Create users
            User user1 = new User(1, "user1", "password", "user1@example.com", "John", "Doe", "Desc", null, false);
            User user2 = new User(2, "user2", "password", "user2@example.com", "Jane", "Smith", "Desc", null, false);
            User user3 = new User(3, "user3", "password", "user3@example.com", "Alice", "Brown", "Desc", null, false);
            User user4 = new User(4, "user4", "password", "user3@example.com", "Marty", "Paulson", "Desc", null, false);

            userManager.AddUser(user1);
            userManager.AddUser(user2);
            userManager.AddUser(user3);
            userManager.AddUser(user4);

            // give users watchlists

            watchlistManager.AddWatchlist(user1.Id);
            watchlistManager.AddWatchlist(user2.Id);
            watchlistManager.AddWatchlist(user3.Id);
            watchlistManager.AddWatchlist(user4.Id);

            // Create content
            Content content1 = new Movie(1, "Content 1", "Description 1", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content2 = new Serie(2, "Content 2", "Description 2", "Genre 2", DateTime.Now, 4, 4);
            Content content3 = new Movie(3, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content4 = new Serie(4, "Content 4", "Description 4", "Genre 2", DateTime.Now, 4, 4);
            Content content5 = new Movie(5, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content6 = new Movie(6, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content7 = new Movie(7, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content8 = new Movie(8, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content9 = new Movie(9, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content10 = new Movie(10, "Content 3", "Description 3", "Genre 1", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);

            contentManager.AddContent(content1);
            contentManager.AddContent(content2);
            contentManager.AddContent(content3);
            contentManager.AddContent(content4);
            contentManager.AddContent(content5);
            contentManager.AddContent(content6);
            contentManager.AddContent(content7);
            contentManager.AddContent(content8);
            contentManager.AddContent(content9);
            contentManager.AddContent(content10);

            // Add content to watchlists
            watchlistManager.AddContentToWatchlist(content1.ContentId, user1.Id); // content 1 user 1
            watchlistManager.AddContentToWatchlist(content2.ContentId, user1.Id); // content 2 user 1
            watchlistManager.AddContentToWatchlist(content1.ContentId, user2.Id); // content 1 user 2
            watchlistManager.AddContentToWatchlist(content2.ContentId, user2.Id); // content 2 user 2
            watchlistManager.AddContentToWatchlist(content3.ContentId, user2.Id); // content 3 user 2
            watchlistManager.AddContentToWatchlist(content9.ContentId, user2.Id); // content 9 user 2
            watchlistManager.AddContentToWatchlist(content3.ContentId, user3.Id); // content 3 user 3
            watchlistManager.AddContentToWatchlist(content4.ContentId, user3.Id); // content 4 user 3
            watchlistManager.AddContentToWatchlist(content1.ContentId, user3.Id); // content 1 user 3
            watchlistManager.AddContentToWatchlist(content9.ContentId, user3.Id); // content 9 user 3
            watchlistManager.AddContentToWatchlist(content10.ContentId, user3.Id); 

        }

        [TestMethod]
        public void RecommendContent_ShouldReturnExpectedRecommendations()
        {
            // Act
            var recommendations = recommendationSystem.RecommendContent(1);

            // Assert
            Assert.AreEqual(3, recommendations.Length);
            Assert.AreEqual(3, recommendations[0].ContentId);
        }
        [TestMethod]
        public void RecommendContent_ReturnNothing()
        {
            // Act
            var recommendations = recommendationSystem.RecommendContent(4);

            // Assert
            Assert.AreEqual(0, recommendations.Length);
        }
    }
}
 