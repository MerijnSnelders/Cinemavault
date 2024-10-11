using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class SerieTest
    {
        [TestMethod]
        public void SerieConstructor_ShouldInitializeInheritedAndSerieProperties()
        {
            // Arrange
            int expectedContentId = 1;
            string expectedTitle = "Breaking Bad";
            string expectedDescription = "A high school chemistry teacher turned meth producer";
            string expectedGenre = "Crime";
            DateTime expectedReleaseDate = new DateTime(2008, 1, 20);
            int expectedSeasons = 5;
            int expectedEpisodes = 62;

            // Act
            Serie serie = new Serie(expectedContentId, expectedTitle, expectedDescription, expectedGenre, expectedReleaseDate, expectedSeasons, expectedEpisodes);

            // Assert
            Assert.AreEqual(expectedContentId, serie.ContentId, "ContentId did not return the expected value.");
            Assert.AreEqual(expectedTitle, serie.Title, "Title did not return the expected value.");
            Assert.AreEqual(expectedDescription, serie.Description, "Description did not return the expected value.");
            Assert.AreEqual(expectedGenre, serie.Genre, "Genre did not return the expected value.");
            Assert.AreEqual(expectedReleaseDate, serie.ReleaseDate, "ReleaseDate did not return the expected value.");

            Assert.AreEqual(expectedSeasons, serie.Seasons, "Seasons did not return the expected value.");
            Assert.AreEqual(expectedEpisodes, serie.Episodes, "Episodes did not return the expected value.");
        }

        [TestMethod]
        public void IsLongForm_ShouldReturnTrue_WhenSeasonsAre3OrMoreOrEpisodesAre50OrMore()
        {
            // Arrange
            Serie serie = new Serie(2, "Game of Thrones", "Epic fantasy", "Fantasy", new DateTime(2011, 4, 17), 8, 73);

            // Act
            bool isLongForm = serie.IsLongForm();

            // Assert
            Assert.IsTrue(isLongForm, "IsLongForm did not return true for a series with 3 or more seasons or 50 or more episodes.");
        }

        [TestMethod]
        public void IsLongForm_ShouldReturnFalse_WhenSeasonsAreLessThan3AndEpisodesAreLessThan50()
        {
            // Arrange
            Serie serie = new Serie(3, "Chernobyl", "Historical drama", "Drama", new DateTime(2019, 5, 6), 1, 5);

            // Act
            bool isLongForm = serie.IsLongForm();

            // Assert
            Assert.IsFalse(isLongForm, "IsLongForm did not return false for a series with less than 3 seasons and less than 50 episodes.");
        }

        [TestMethod]
        public void IsShortForm_ShouldReturnTrue_WhenSeasonsAre2OrLessAndEpisodesAre10OrLess()
        {
            // Arrange
            Serie serie = new Serie(4, "Fleabag", "Comedy-drama", "Comedy", new DateTime(2016, 7, 21), 2, 6);

            // Act
            bool isShortForm = serie.IsShortForm();

            // Assert
            Assert.IsTrue(isShortForm, "IsShortForm did not return true for a series with 2 or fewer seasons and 10 or fewer episodes.");
        }

        [TestMethod]
        public void IsShortForm_ShouldReturnFalse_WhenSeasonsAreMoreThan2OrEpisodesAreMoreThan10()
        {
            // Arrange
            Serie serie = new Serie(5, "The Mandalorian", "Space western", "Sci-Fi", new DateTime(2019, 11, 12), 3, 24);

            // Act
            bool isShortForm = serie.IsShortForm();

            // Assert
            Assert.IsFalse(isShortForm, "IsShortForm did not return false for a series with more than 2 seasons or more than 10 episodes.");
        }
    }
}
