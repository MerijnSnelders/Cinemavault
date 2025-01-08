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
    public class WatchlistManagerTest
    {
        private IWatchlistDbHelper fakeWatchlistDbHelper;
        private WatchlistManager watchlistManager;
        [TestInitialize]
        public void Setup()
        {
            fakeWatchlistDbHelper = new FakeWatchlistDbHelper();
            watchlistManager = new WatchlistManager(fakeWatchlistDbHelper);
        }
        [TestMethod]
        public void AddWatchlistTest_ShouldAddWatchlist()
        {
            // Arrange
            int userid = 1;
            // Act
            watchlistManager.AddWatchlist(userid);
            // Assert
            Assert.AreEqual(watchlistManager.GetWatchlistForUser(userid).Id, 1);

        }
        [TestMethod]
        public void AddWatchlistTestWithValueLowerThan1_ShouldReturnOutOfRangeExecption()
        {
            // Arrange
            int userid = -2;
            // Assert                                                // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.AddWatchlist(userid));
        }
        [TestMethod]
        public void GetWatchlistIdForUserTest_ShouldGetWatchlistIdForUser()
        {
            // Arrange
            int userid = 1;
            watchlistManager.AddWatchlist(userid);
            // Act
            var watchlistId = watchlistManager.GetWatchlistIdForUser(userid);
            // Assert
            Assert.AreEqual(watchlistId, 1);
        }
        [TestMethod]
        public void GetWatchlistIdForUserWithValueOutOfRangeTest_ShouldReturnOutOfRangeExecption()
        {
            // Arrange
            int userid = 1;
            watchlistManager.AddWatchlist(userid);
            int userID = -3;
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.GetWatchlistIdForUser(userID));
        }
        [TestMethod]
        public void AddContentToWatchlistTest_ShouldAddContentToWatchlist()
        {
            // Arrange
            int userId = 1;
            int contentId = 1;
            watchlistManager.AddWatchlist(userId);
            // Act
            watchlistManager.AddContentToWatchlist(1, userId);
            // Assert
            Assert.AreEqual(watchlistManager.GetWatchlistForUser(userId).Contents[0].ContentId, contentId);
        }
        [TestMethod]
        [DataRow("-2", "1")]
        [DataRow("1", "-1")]
        public void AddContentToWatchlistWithWrongIdTest_ShouldThrowAnExceptionoutOfRangeArgument(string userId, string ContentId)
        {
            // Arrange
            int userid = 1; // correct id for adding a watchlist
            int contentId = int.Parse(ContentId); // incorrect id
            int UserId = int.Parse(userId); // incorrect id
            watchlistManager.AddWatchlist(userid);
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.AddContentToWatchlist(contentId, UserId));
        }
        [TestMethod]
        public void GetWatchlistForUserTest_ShouldGetWatchlistForUser()
        {
            // Arrange
            int userId = 1;
            watchlistManager.AddWatchlist(userId);
            // Act
            var watchlist = watchlistManager.GetWatchlistForUser(userId);
            // Assert
            Assert.AreEqual(watchlist.UserId, userId);
        }
        [TestMethod]
        public void GetWatchlistForUserWithWrongValuesTest_ShouldThrowAnExceptionoutOfRangeArgument()
        {
            // Arrange
            int userId = 1;
            watchlistManager.AddWatchlist(userId);
            userId = -3;
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.GetWatchlistForUser(userId));
        }
        [TestMethod]
        public void ContentIsAddedByUserTest_ShouldreturnTrueWhenAdded()
        {
            // Arrange
            int userId = 1;
            int contentId  = 1;
            watchlistManager.AddWatchlist(userId);
            watchlistManager.AddContentToWatchlist(contentId, userId);
            // Act
            var isAdded = watchlistManager.ContentIsAddedByUser(userId, contentId);
            // Assert
            Assert.IsTrue(isAdded);
        }
        [TestMethod]
        public void ContentIsAddedByUserTest_ShouldreturnFalseWhenNotAdded()
        {
            // Arrange
            int userId = 1;
            int contentId = 1;
            watchlistManager.AddWatchlist(userId);
            // Act
            var isAdded = watchlistManager.ContentIsAddedByUser(userId, contentId);
            // Assert
            Assert.IsFalse(isAdded);
        }
        [TestMethod]
        [DataRow("-2", "1")]
        [DataRow("1", "-1")]
        public void ContentIsAddedByUserWithWrongIdTest_ShouldThrowAnExceptionoutOfRangeArgument(string userId, string ContentId)
        {
            // Arrange
            int contentId = int.Parse(ContentId); // incorrect id
            int UserId = int.Parse(userId); // incorrect id
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.ContentIsAddedByUser(contentId, UserId));
        }
        [TestMethod]
        public void RemoveContentFromWatchlistTest_ShouldRemoveContentFromWatchlist()
        {
            // Arrange
            int userId = 1;
            int contentId = 1;
            int ContentId = 2;
            watchlistManager.AddWatchlist(userId);
            watchlistManager.AddContentToWatchlist(contentId, userId);
            watchlistManager.AddContentToWatchlist(ContentId, userId);
            // Act
            watchlistManager.RemoveContentFromWatchlist(userId, contentId);
            // Assert
            Assert.AreEqual(watchlistManager.GetWatchlistForUser(userId).Contents.Length, 1);
            Assert.AreEqual(watchlistManager.GetWatchlistForUser(userId).Contents[0].ContentId, 2);
        }
        [TestMethod]
        [DataRow("-2", "1")]
        [DataRow("1", "-1")]
        public void RemoveContentFromWatchlistWithWrongIdTest_ShouldThrowAnExceptionoutOfRangeArgument(string userId, string ContentId)
        {
            // Arrange
            int contentId = int.Parse(ContentId); // incorrect id
            int UserId = int.Parse(userId); // incorrect id
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.RemoveContentFromWatchlist(contentId, UserId));
        }
        [TestMethod]
        public void userIdCheckTest_ShouldNotThrowAnException()
        {
            // Arrange
            int userId = 1;
            // Act & Assert
            try
            {
                watchlistManager.contentIdCheck(userId);
            }
            catch (Exception ex)
            {
                Assert.Fail($"An exception was thrown: {ex.Message}");
            }
        }
        [TestMethod]
        public void userIdCheckTest_ShouldThrowAnException()
        {
            // Arrange
            int userId = -1;
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.contentIdCheck(userId));
        }
        [TestMethod]
        public void contentIdCheckTest_ShouldNotThrowAnException()
        {
            // Arrange
            int contentId = 1;
            // Act & Assert
            try
            {
                watchlistManager.contentIdCheck(contentId);
            }
            catch (Exception ex)
            {
                Assert.Fail($"An exception was thrown: {ex.Message}");
            }
        }
        [TestMethod]
        public void contentIdCheckTest_ShouldThrowAnException()
        {
            // Arrange
            int contentId = -1;
            // Assert                                                 // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => watchlistManager.contentIdCheck(contentId));
        }
    }
}
