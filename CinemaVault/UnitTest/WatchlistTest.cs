using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace UnitTest
{
    [TestClass]
    public class WatchlistTest
    {
        [TestMethod]
        public void Watchlist_Constructor_InitializesCorrectly()
        {
            // Arrange
            int id = 1;
            int userId = 1;
            Content[] contents = new Content[] { new Movie(1, "siu", "siu", "drama", DateTime.Now, "hans zimmer", TimeSpan.Zero) };

            // Act
            Watchlist watchlist = new Watchlist(id, userId, contents);

            // Assert
            Assert.AreEqual(id, watchlist.Id);
            Assert.AreEqual(userId, watchlist.UserId);
            Assert.AreEqual(contents[0].ContentId, watchlist.Contents[0].ContentId);
        }
    }
}
