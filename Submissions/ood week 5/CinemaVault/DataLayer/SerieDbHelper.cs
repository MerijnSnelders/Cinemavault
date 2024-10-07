using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class SerieDbHelper : ISerieDbHelper
    {
        private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
        public SerieDbHelper() { }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public void AddSerie(Serie serie, int contentId)
        {
            var conn = GetConnection();

            string sql = @"INSERT INTO [Serie] (ContentId, Seasons, Episodes)
                           VALUES (@contentId, @seasons, @episodes)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@contentId", contentId);
            cmd.Parameters.AddWithValue("@seasons", serie.Seasons);
            cmd.Parameters.AddWithValue("@episodes", serie.Episodes);
            
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public void DeleteSerie(Serie serie)
        {
            var conn = GetConnection();

            string sql = @"DELETE FROM [Serie]
                           WHERE ContentId = @id";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", serie.ContentId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public List<string> GetSerie(int id)
        {
            List<string> list = new List<string>();
            var conn = GetConnection();

            string sql = @"SELECT Seasons, Episodes
                           FROM Serie WHERE ContentId = @id";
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
        public void UpdateSerie(int contentId, int Seasons, int Episodes)
        {
            var conn = GetConnection();

            string sql = @"UPDATE [Serie] SET Seasons = @seasons, episodes = @episodes
                        WHERE ContentId = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@seasons", Seasons);
            cmd.Parameters.AddWithValue("@episodes", Episodes);
            cmd.Parameters.AddWithValue("@id", contentId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
