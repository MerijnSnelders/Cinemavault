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
    public class MixerReccomendationTest
    {
        private IRecommendationSystem mixerSystem;
        private UserManager userManager;
        private ContentManager contentManager;
        private WatchlistManager watchlistManager;
        [TestInitialize]
        public void Setup()
        {
            userManager = new UserManager(new FakeUserDbHelper());
            contentManager = new ContentManager(new FakeContentDbHelper());
            watchlistManager = new WatchlistManager(new FakeWatchlistDbHelper());

            // Set up mock data
            SetupMockData();
        }
        private void SetupMockData()
        {
            // Create users
            User user1 = new User(1, "user1", "password", "user1@example.com", "John", "Doe", "Desc", new string[] {"Action", "Comedy"}, false);
            User user2 = new User(2, "user2", "password", "user2@example.com", "Jane", "Smith", "Desc", new string[] { "Action", "Comedy" }, false);
            User user3 = new User(3, "user3", "password", "user3@example.com", "Alice", "Brown", "Desc", new string[] { "Action", "Comedy" }, false);
            User user4 = new User(4, "user4", "password", "user4@example.com", "Marty", "Paulson", "Desc", new string[] { "Action", "Comedy" }, false);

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
            Content content1 = new Movie(1, "Content 1", "Description 1", "Action", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content2 = new Serie(2, "Content 2", "Description 2", "Love", DateTime.Now, 4, 4);
            Content content3 = new Movie(3, "Content 3", "Description 3", "Action", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content4 = new Serie(4, "Content 4", "Description 4", "Comedy", DateTime.Now, 4, 4);
            Content content5 = new Movie(5, "Content 5", "Description 5", "Love", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content6 = new Movie(6, "Content 6", "Description 6", "Comedy", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content7 = new Movie(7, "Content 7", "Description 7", "Action", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content8 = new Movie(8, "Content 8", "Description 8", "Drama", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content9 = new Movie(9, "Content 9", "Description 9", "Love", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);
            Content content10 = new Movie(10, "Content 10", "Description 10", "Love", DateTime.Now, "Ronaldo", TimeSpan.MaxValue);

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
            watchlistManager.AddContentToWatchlist(content10.ContentId, user3.Id); // content 10 user 3
        }
        [TestMethod]
        public void ReccomendContent_ShouldReccomendContentCorrectlyWithBothStratergies()
        {
            // Arrange
            IRecommendationSystem[] recommendationSystems = { new GenreRecommendation(userManager, contentManager), new UserRecommendation(userManager, contentManager, watchlistManager) };
            mixerSystem = new MixerRecommendation(recommendationSystems);

            // Act
            var recommendations = mixerSystem.RecommendContent(1);

            // Assert
            Assert.AreEqual(2, recommendations.Length); // varchet contetn ook checken
        }
        [TestMethod]
        public void ReccomendContent_ShouldReccomendContentCorrectlyWithGenreStratergie()
        {
            // Arrange
            IRecommendationSystem[] recommendationSystems = { new GenreRecommendation(userManager, contentManager) };
            mixerSystem = new MixerRecommendation(recommendationSystems);

            // Act
            var recommendations = mixerSystem.RecommendContent(1);

            // Assert
            Assert.AreEqual(5, recommendations.Length);
        }
        [TestMethod]
        public void ReccomendContent_ShouldReccomendContentCorrectlyWithUserStratergies()
        {
            // Arrange
            IRecommendationSystem[] recommendationSystems = {new UserRecommendation(userManager, contentManager, watchlistManager) };
            mixerSystem = new MixerRecommendation(recommendationSystems);

            // Act
            var recommendations = mixerSystem.RecommendContent(1);

            // Assert
            Assert.AreEqual(3, recommendations.Length);
        }
        [TestMethod]
        public void ReccomendContent_ShouldThrowExecptionWhenUserIdIsWrong()
        {
            // Arrange
            IRecommendationSystem[] recommendationSystems = { new GenreRecommendation(userManager, contentManager), new UserRecommendation(userManager, contentManager, watchlistManager) };
            mixerSystem = new MixerRecommendation(recommendationSystems);

            // Assert                                Act
            Assert.ThrowsException<Exception>(() => { mixerSystem.RecommendContent(9); });
        }
    }
}
