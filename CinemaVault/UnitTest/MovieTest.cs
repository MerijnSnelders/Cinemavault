using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class MovieTest
    {
        [TestMethod]
        public void MovieConstructor_ShouldInitializeInheritedAndMovieProperties()
        {
            // Arrange
            int expectedContentId = 1;
            string expectedTitle = "Inception";
            string expectedDescription = "A mind-bending thriller";
            string expectedGenre = "Sci-Fi";
            DateTime expectedReleaseDate = new DateTime(2010, 7, 16);
            string expectedDirector = "Christopher Nolan";
            TimeSpan expectedDuration = TimeSpan.FromMinutes(148);

            // Act
            Movie movie = new Movie(expectedContentId, expectedTitle, expectedDescription, expectedGenre, expectedReleaseDate, expectedDirector, expectedDuration);

            // Assert
            Assert.AreEqual(expectedContentId, movie.ContentId, "ContentId did not return the expected value.");
            Assert.AreEqual(expectedTitle, movie.Title, "Title did not return the expected value.");
            Assert.AreEqual(expectedDescription, movie.Description, "Description did not return the expected value.");
            Assert.AreEqual(expectedGenre, movie.Genre, "Genre did not return the expected value.");
            Assert.AreEqual(expectedReleaseDate, movie.ReleaseDate, "ReleaseDate did not return the expected value.");

            Assert.AreEqual(expectedDirector, movie.Director, "Director did not return the expected value.");
            Assert.AreEqual(expectedDuration, movie.Duration, "Duration did not return the expected value.");
        }

        [TestMethod]
        public void IsLongForm_ShouldReturnTrue_WhenDurationIsMoreThan120Minutes()
        {
            // Arrange
            Movie movie = new Movie(2, "The Godfather", "Mafia drama", "Crime", new DateTime(1972, 3, 24), "Francis Ford Coppola", TimeSpan.FromMinutes(175));

            // Act
            bool isLongForm = movie.IsLongForm();

            // Assert
            Assert.IsTrue(isLongForm, "IsLongForm did not return true for a movie longer than 120 minutes.");
        }

        [TestMethod]
        public void IsLongForm_ShouldReturnFalse_WhenDurationIs120MinutesOrLess()
        {
            // Arrange
            Movie movie = new Movie(3, "Toy Story", "Animated adventure", "Animation", new DateTime(1995, 11, 22), "John Lasseter", TimeSpan.FromMinutes(120));

            // Act
            bool isLongForm = movie.IsLongForm();

            // Assert
            Assert.IsFalse(isLongForm, "IsLongForm did not return false for a movie that is 120 minutes or less.");
        }

        [TestMethod]
        public void IsShortForm_ShouldReturnTrue_WhenDurationIs90MinutesOrLess()
        {
            // Arrange
            Movie movie = new Movie(4, "The Lion King", "Animated classic", "Animation", new DateTime(1994, 6, 24), "Roger Allers", TimeSpan.FromMinutes(89));

            // Act
            bool isShortForm = movie.IsShortForm();

            // Assert
            Assert.IsTrue(isShortForm, "IsShortForm did not return true for a movie 90 minutes or less.");
        }

        [TestMethod]
        public void IsShortForm_ShouldReturnFalse_WhenDurationIsMoreThan90Minutes()
        {
            // Arrange
            Movie movie = new Movie(5, "The Dark Knight", "Superhero thriller", "Action", new DateTime(2008, 7, 18), "Christopher Nolan", TimeSpan.FromMinutes(152));

            // Act
            bool isShortForm = movie.IsShortForm();

            // Assert
            Assert.IsFalse(isShortForm, "IsShortForm did not return false for a movie longer than 90 minutes.");
        }
    }
}
