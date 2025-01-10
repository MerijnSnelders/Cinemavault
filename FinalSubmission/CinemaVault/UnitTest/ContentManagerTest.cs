using DataLayer.Entitys;
using DataLayer;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlTypes;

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
        public void AddContent_ShouldAddSerie()
        {
            // Arrange
            Content serie = new Serie(1, "The Boys", "A mind-bending serie", "Sci-Fi", DateTime.Now, 4, 4);

            // Act
            contentManager.AddContent(serie);

            // Assert
            Content[] contents = contentManager.GetAllContent();
            Assert.AreEqual(1, contents.Length);
            Assert.AreEqual(contents[0], serie);
        }
        [TestMethod]
        public void AddContent_ShouldThrowAnExceptionWhenNull()
        {
            // Arrange
            Content nullContent = null;

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => contentManager.AddContent(nullContent));
        }

        [TestMethod]
        [DataRow("TestContent", "description", "Action", "2024-01-01", true, "This is over 100 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "23:59:59", "4", "4")]
        [DataRow("TestContent", "description", "Action", "2024-01-01", false, "Nolan", "23:59:59", "-4", "4")]
        public void AddContent_ShouldThrowAnExceptionWithWrongValues(string title, string description, string genre, string dateTime, bool IsMovie, string director, string timeSpan, string episodes, string seasons)
        {
            // Arrange
            Content content = null;
            DateTime date = DateTime.Parse(dateTime);
            if (IsMovie)
            {
                TimeSpan span = TimeSpan.Parse(timeSpan);
                content = new Movie(1, title, description, genre, date, director, span);
            }
            else
            {
                int season = int.Parse(seasons);
                int episode = int.Parse(episodes);
                content = new Serie(1, title, description, genre, date, season, episode);
            }

            // Assert                                           Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => contentManager.AddContent(content));
        }
        [TestMethod]
        public void RemoveContent_ShouldRemoveMovie()
        {
            // Arrange
            Content movie = new Movie(1, "Inception", "A mind-bending thriller", "Sci-Fi", DateTime.Now, "Christopher Nolan", TimeSpan.FromHours(2.5));
            contentManager.AddContent(movie);

            // Act
            contentManager.RemoveContent(movie);

            // Assert
            Content[] contents = contentManager.GetAllContent();
            Assert.AreEqual(0, contents.Length);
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
            Content[] contents = contentManager.GetAllContent();
            Assert.AreEqual(0, contents.Length);
        }

        [TestMethod]
        public void RemoveContent_ShouldThrowAnExceptionWhenNull()
        {
            // Arrange
            Content nullContent = null;

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => contentManager.RemoveContent(nullContent));
        }

        [TestMethod]
        [DataRow("TestContent", "description", "Action", "2024-01-01", true, "This is over 100 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "23:59:59", "4", "4")]
        [DataRow("TestContent", "description", "Action", "2024-01-01", false, "Nolan", "23:59:59", "-4", "4")]
        public void RemoveContent_ShouldThrowAnExceptionWithWrongValues(string title, string description, string genre, string dateTime, bool IsMovie, string director, string timeSpan, string episodes, string seasons)
        {
            // Arrange
            Content content = null;
            DateTime date = DateTime.Parse(dateTime);
            if (IsMovie)
            {
                TimeSpan span = TimeSpan.Parse(timeSpan);
                content = new Movie(1, title, description, genre, date, director, span);
            }
            else
            {
                int season = int.Parse(seasons);
                int episode = int.Parse(episodes);
                content = new Serie(1, title, description, genre, date, season, episode);
            }

            // Assert                                           Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => contentManager.RemoveContent(content));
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
        public void UpdateContent_ShouldThrowAnExceptionWhenWrongValues()
        {
            // Arrange                                          Act
            Assert.ThrowsException<ArgumentNullException>(() => contentManager.UpdateContent(1, "", "Exploring space and time", "Sci-Fi", DateTime.Now, true, "Christopher Nolan", TimeSpan.FromHours(3), 0, 0));
        }
        [TestMethod]
        public void UpdateContent_ShouldNotUpdate()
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
        public void GetContent_ShouldReturnContentFromDbHelper()
        {
            // Arrange
            Content movie = new Movie(1, "Interstellar", "A space exploration film", "Sci-Fi", DateTime.Now, "Christopher Nolan", TimeSpan.FromHours(2.75));
            contentManager.AddContent(movie);
            
            //Act
            Content result = contentManager.GetContent(1);

            // Assert
            Assert.AreEqual(movie, result);
        }
        [TestMethod]
        public void GetContent_ShouldReturnNullWhenWrongIdFromDbHelper()
        {
            //Act
            Content result = contentManager.GetContent(1);

            // Assert
            Assert.IsNull(result);
        }
        [TestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        public void GetContent_ShouldThrowExeceptionWithWrongValues(string id)
        {
            // Arrange
            int Id = int.Parse(id);

            // Assert                               Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => contentManager.GetContent(Id));
        }
        [TestMethod]
        public void SearchContent_ShouldReturnMatchingContent()
        {
            // Arrange
            Content movie = new Movie(1, "Matrix", "A cyberpunk movie", "Sci-Fi", DateTime.Now, "Wachowski Brothers", TimeSpan.FromHours(2.5));
            contentManager.AddContent(movie);

            // Act
            Content[] searchResults = contentManager.SearchContent("Matrix", 1, 3);

            // Assert
            Assert.AreEqual(1, searchResults.Length);
            Assert.AreEqual(searchResults[0], movie);
        }
        [TestMethod]
        public void SearchContent_ShouldThrowAnExceptionWhenQueryIsNull()
        {
            // Arrange
            string query = null;

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => contentManager.SearchContent(query, 3, 3));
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
        [TestMethod]
        public void ContentCheckPassesAllChecks()
        {
            // Arrange
            string title = "Title";
            string description = "Description";
            string genre = "Genre";
            DateTime dateTime = DateTime.Now;
            bool isMovie = true;
            string director = "Director";
            TimeSpan timeSpan = TimeSpan.MaxValue;
            int episodes = 4;
            int seasons = 4;

            // Act & Assert
            try
            {
                contentManager.ContentCheck(title, description, genre, dateTime, isMovie, director, timeSpan, episodes, seasons);
                Assert.IsTrue(true, "No exception should be thrown for valid input.");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Unexpected exception was thrown: {ex.Message}");
            }
        }
        
        [TestMethod]
        [DataRow("", "Description", "Genre", "2023-12-01", true, "Director", "23:59:59", 4, 4)]
        [DataRow("Title", "", "Genre", "2023-12-01", true, "Director", "23:59:59", 4, 4)]
        [DataRow("Title", "Description", "", "2023-12-01", true, "Director", "23:59:59", 4, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", true, "", "23:59:59", 4, 4)]
        public void ContentCheck_ShouldThrowAnExeceptionWhenSomeValueIsEmpty(string title, string description, string genre, string dateTimeString, bool isMovie, string director, string timeSpanString, int episodes, int seasons)
        {
            // Arrange
            DateTime dateTime = DateTime.Parse(dateTimeString);
            TimeSpan timeSpan = TimeSpan.Parse(timeSpanString);
             
            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => contentManager.ContentCheck(title, description, genre, dateTime, isMovie, director, timeSpan, episodes, seasons));
        }
        [TestMethod]
        [DataRow("This is over 50 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "Description", "Genre", "2023-12-01", true, "Director", "23:59:59", 4, 4)]
        [DataRow("Title", "Description", "This is over 50 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "2023-12-01", true, "Director", "23:59:59", 4, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", true, "This is over 100 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "23:59:59", 4, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", true, "Director", "-10:00:00", 4, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", false, "Director", "23:59:59", 0, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", false, "Director", "23:59:59", -1, 4)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", false, "Director", "23:59:59", 4, 0)]
        [DataRow("Title", "Description", "Genre", "2023-12-01", false, "Director", "23:59:59", 4, -1)]
        public void ContentCheck_ShouldThrowAnExeceptionWhenSomeValueIsWrong(string title, string description, string genre, string dateTimeString, bool isMovie, string director, string timeSpanString, int episodes, int seasons)
        {
            // Arrange
            DateTime dateTime = DateTime.Parse(dateTimeString);
            TimeSpan timeSpan = TimeSpan.Parse(timeSpanString);

            // Assert                               Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => contentManager.ContentCheck(title, description, genre, dateTime, isMovie, director, timeSpan, episodes, seasons));
        }
        [TestMethod]
        public void GetAllGenres_ShouldReturnAllGenresFromDbHelper()
        {
            // Act
            string[] genres = contentManager.GetAllGenres();

            // Assert
            Assert.AreEqual(2, genres.Length);
        }

    }
}
