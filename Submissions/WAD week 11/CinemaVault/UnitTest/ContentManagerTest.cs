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
    public class ContentManagerTest
    {
        private IContentDbHelper fakeContentDbHelper;
        private ContentManager contentManager;

        [TestInitialize]
        public void Setup()
        {
            fakeContentDbHelper = new FakeContentDbHelper();
            contentManager = new ContentManager(fakeContentDbHelper);
        }

        [TestMethod]
        public void AddContent_ShouldAddMovie()
        {
            // Arrange
            Content movie = new Movie(1, "Inception", "A mind-bending thriller", "Sci-Fi", DateTime.Now, "Christopher Nolan", TimeSpan.FromHours(2.5));

            // Act
            contentManager.AddContent(movie);

            // Assert
            Content[] contents = fakeContentDbHelper.GetAllContent();
            Assert.AreEqual(1, contents.Length);
            Assert.AreEqual(contents[0], movie);
        }

        [TestMethod]
        public void RemoveContent_ShouldRemoveSerie()
        {
            // Arrange
            Content serie = new Serie(2, "Breaking Bad", "A high school teacher turned drug kingpin", "Crime", DateTime.Now, 5, 62);
            contentManager.AddContent(serie);

            // Act
            contentManager.RemoveContent(serie);

            // Assert
            Content[] contents = fakeContentDbHelper.GetAllContent();
            Assert.AreEqual(0, contents.Length);
        }

        [TestMethod]
        public void UpdateContent_ShouldUpdateMovie()
        {
            // Arrange
            Content movie = new Movie(1, "Interstellar", "A space exploration film", "Sci-Fi", DateTime.Now, "Christopher Nolan", TimeSpan.FromHours(2.75));
            contentManager.AddContent(movie);

            // Act
            contentManager.UpdateContent(1, "Interstellar", "Exploring space and time", "Sci-Fi", DateTime.Now, true, "Christopher Nolan", TimeSpan.FromHours(3), 0, 0);

            // Assert
            Content updatedMovie = fakeContentDbHelper.GetContent(1);
            Assert.AreEqual("Exploring space and time", updatedMovie.Description);
            Assert.AreEqual(TimeSpan.FromHours(3), ((Movie)updatedMovie).Duration);
        }

        [TestMethod]
        public void SearchContent_ShouldReturnMatchingContent()
        {
            // Arrange
            Content movie = new Movie(1, "Matrix", "A cyberpunk movie", "Sci-Fi", DateTime.Now, "Wachowski Brothers", TimeSpan.FromHours(2.5));
            contentManager.AddContent(movie);

            // Act
            Content[] searchResults = contentManager.SearchContent("Matrix");

            // Assert
            Assert.AreEqual(1, searchResults.Length);
            Assert.AreEqual(searchResults[0], movie);
        }

        [TestMethod]
        public void GetAllContent_ShouldReturnAllContent()
        {
            // Arrange
            Content movie = new Movie(1, "Tenet", "A time manipulation thriller", "Sci-Fi", DateTime.Now, "Christopher Nolan", TimeSpan.FromHours(2.5));
            Content serie = new Serie(2, "Dark", "A time-travel mystery", "Sci-Fi", DateTime.Now, 3, 26);
            contentManager.AddContent(movie);
            contentManager.AddContent(serie);

            // Act
            Content[] allContents = contentManager.GetAllContent();

            // Assert
            Assert.AreEqual(2, allContents.Length);
            Assert.AreEqual(allContents[0], movie);
            Assert.AreEqual(allContents[1], serie);
        }
    }
}
