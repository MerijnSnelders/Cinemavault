using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class MovieDbHelper : IMovieDbHelper
    {
        private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
        public MovieDbHelper() 
        {
        }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public void AddMovie(Movie movie, int contentId) 
        {
            var conn = GetConnection();

            string sql = @"INSERT INTO [Movie] (ContentId, Director, Duration)
                           VALUES (@contentId, @director, @duration)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@contentId", contentId);
            cmd.Parameters.AddWithValue("@director", movie.Director);
            cmd.Parameters.AddWithValue("@duration", movie.Duration);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public void DeleteMovie(Movie movie)
        {
            var conn = GetConnection();

            string sql = @"DELETE FROM [Movie]
                           WHERE ContentId = @id";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", movie.ContentId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public List<string> GetMovie(int id)
        {
            List<string> list = new List<string>(); 
            var conn = GetConnection();

            string sql = @"SELECT Director, Duration
                           FROM Movie WHERE ContentId = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr[0].ToString());
                list.Add(dr[1].ToString());
            }
            conn.Close();
            return list;
        }
        public void UpdateMovie(int contentId, string Director, TimeSpan Duration)
        {
            var conn = GetConnection();

            string sql = @"UPDATE [Movie] SET Director = @director, Duration = @duration
                        WHERE ContentId = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@director", Director);
            cmd.Parameters.AddWithValue("@duration", Duration);
            cmd.Parameters.AddWithValue("@id", contentId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
