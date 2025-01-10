using DataLayer.Entitys;
using System.Data.SqlClient;

namespace DataLayer
{
    public class ContentDbHelper : IContentDbHelper
    {
        private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
        private IMovieDbHelper movieDbHelper;
        private ISerieDbHelper serieDbHelper;
        public ContentDbHelper(IMovieDbHelper movieDbHelper, ISerieDbHelper serieDbHelper) 
        {
            this.movieDbHelper = movieDbHelper;
            this.serieDbHelper = serieDbHelper;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public void AddContent(Content content)
        {
            var conn = GetConnection();
            string sql = @"INSERT INTO [Content] (Title, Description, Genre, ReleaseDate)
                           VALUES (@title, @description, @genre, @releaseDate)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@title", content.Title);
            cmd.Parameters.AddWithValue("@description", content.Description);
            cmd.Parameters.AddWithValue("@genre", content.Genre);
            cmd.Parameters.AddWithValue("@releaseDate", content.ReleaseDate);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            sql = @"SELECT Id FROM Content order by Id desc";
            cmd = new SqlCommand(sql, conn);

            conn.Open();
            int newContentId = (int)cmd.ExecuteScalar();
            conn.Close();

            try
            {
                Movie movie = (Movie)content;
                movieDbHelper.AddMovie(movie, newContentId);
            }
            catch (InvalidCastException)
            {
                Serie serie = (Serie)content;
                serieDbHelper.AddSerie(serie, newContentId);
            }
        }
        public void RemoveContent(Content content)
        {
            var conn = GetConnection();
            string sql = @"DELETE FROM [Content]
                           WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", content.ContentId);

            try
            {
                Movie movie = (Movie)content;
                movieDbHelper.DeleteMovie(movie);
            }
            catch(InvalidCastException)
            {
                Serie serie = (Serie)content;
                serieDbHelper.DeleteSerie(serie);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void UpdateContent(int id, string title, string description, string genre, DateTime releaseDate, bool IsMovie, string director, TimeSpan duration, int episodes, int seasons)
        {
            var conn = GetConnection();
            string sql = @"UPDATE [Content] SET Title = @title, Description = @description, Genre = @genre, ReleaseDate = @releaseDate
                           WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@description", description);
            cmd.Parameters.AddWithValue("@genre", genre);
            cmd.Parameters.AddWithValue("@releaseDate", releaseDate);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            if (IsMovie)
            {
                movieDbHelper.UpdateMovie(id, director, duration);
            }
            else
            {
                serieDbHelper.UpdateSerie(id, seasons, episodes);
            }
        }
        public Content GetContent(int id)
        {
            List<string> movieList = new List<string>();
            Content content = null;

            movieList = movieDbHelper.GetMovie(id);

            var conn = GetConnection();
            string sql = @"SELECT Title, Description, Genre, ReleaseDate
                           FROM [Content] WHERE Id = @id";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);
            if (movieList.Count != 0)
            {
                conn.Open();
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Movie movie = new Movie(id, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), DateTime.Parse(dr[3].ToString()), movieList[0], TimeSpan.Parse(movieList[1]));
                    content = movie;
                }
                conn.Close();
            }
            else
            {
                movieList = serieDbHelper.GetSerie(id);
                conn.Open();
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Serie serie = new Serie(id, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), DateTime.Parse(dr[3].ToString()), int.Parse(movieList[0]), int.Parse(movieList[1]));
                    content = serie;
                }
                conn.Close();
            }


            return content;
        }
        public Content[] SearchContent(string query, int pageNumber, int pageSize)
        {
            List<Content> foundContent = new List<Content>();
            List<string> movieList = new List<string>();

            var conn = GetConnection();
            string sql = @"SELECT * 
                           FROM (SELECT ROW_NUMBER() OVER (ORDER BY Title) AS RowNum, * 
                           FROM Content WHERE Title LIKE @query) AS Result
                           WHERE RowNum BETWEEN @startRow AND @endRow";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@query", "%" + query + "%");
            cmd.Parameters.AddWithValue("@startRow", (pageNumber - 1) * pageSize + 1);
            cmd.Parameters.AddWithValue("@endRow", pageNumber * pageSize);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                movieList = movieDbHelper.GetMovie((int)dr["Id"]);
                if (movieList.Count != 0)
                {
                    foundContent.Add(new Movie(
                        (int)dr["Id"],
                        dr["Title"].ToString(),
                        dr["Description"].ToString(),
                        dr["Genre"].ToString(),
                        DateTime.Parse(dr["ReleaseDate"].ToString()),
                        movieList[0],
                        TimeSpan.Parse(movieList[1])));
                }
                else
                {
                    movieList = serieDbHelper.GetSerie((int)dr["Id"]);
                    foundContent.Add(new Serie(
                        (int)dr["Id"],
                        dr["Title"].ToString(),
                        dr["Description"].ToString(),
                        dr["Genre"].ToString(),
                        DateTime.Parse(dr["ReleaseDate"].ToString()),
                        int.Parse(movieList[0]),
                        int.Parse(movieList[1])));
                }
            }
            conn.Close();

            return foundContent.ToArray();
        }
        public Content[] SearchCsontent(string query)
        {
            List<Content> foundContent = new List<Content>();
            List<string> movieList = new List<string>();

            var conn = GetConnection();
            string sql = @"SELECT * FROM Content 
                           WHERE Title LIKE @query";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@query", "%"+query+"%");

            conn.Open();
            var dr = cmd.ExecuteReader();
            while(dr.Read()) 
            {
                movieList = movieDbHelper.GetMovie((int)dr[0]);
                if (movieList.Count != 0)
                {
                    foundContent.Add(new Movie((int)dr[0],
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        DateTime.Parse(dr[4].ToString()),
                        movieList[0],
                        TimeSpan.Parse(movieList[1])));

                }
                else
                {
                    movieList = serieDbHelper.GetSerie((int)dr[0]);
                    foundContent.Add(new Serie((int)dr[0],
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        DateTime.Parse(dr[4].ToString()),
                        int.Parse(movieList[0]),
                        int.Parse(movieList[1])));
                }
            }
            conn.Close();

            return foundContent.ToArray();
        }
        public Content[] GetAllContent()
        {
            List<Content> Allcontent = new List<Content>();
            List<string> movieList = new List<string>();

            var conn = GetConnection();
            string sql = @"SELECT *
                           FROM [Content]";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            var dr = cmd.ExecuteReader();
           
            while (dr.Read())
            {
                movieList = movieDbHelper.GetMovie((int)dr[0]);
                if (movieList.Count != 0)
                {
                    Allcontent.Add(new Movie((int)dr[0],
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        DateTime.Parse(dr[4].ToString()),
                        movieList[0], 
                        TimeSpan.Parse(movieList[1])));

                }
                else
                {
                    movieList = serieDbHelper.GetSerie((int)dr[0]);
                    Allcontent.Add(new Serie((int)dr[0],
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        DateTime.Parse(dr[4].ToString()),
                        int.Parse(movieList[0]),
                        int.Parse(movieList[1])));
                }
            }
            conn.Close();
            return Allcontent.ToArray();
        }
        public string[] GetAllGenres()
        {
            List<string> genres = new List<string>();
            var conn = GetConnection();
            string sql = @"SELECT DISTINCT Genre
                           FROM Content;";
            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                genres.Add(dr[0].ToString());
            }
            conn.Close();
            return genres.ToArray();
        }
    }
}
