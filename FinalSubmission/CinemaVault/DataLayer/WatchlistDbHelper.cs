using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
	public class WatchlistDbHelper : IWatchlistDbHelper
	{
		private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
		private IContentDbHelper contentDbHelper;
		public WatchlistDbHelper(IContentDbHelper contentDbHelper) 
		{
			this.contentDbHelper = contentDbHelper;
		}

		public SqlConnection GetConnection()
		{
			return new SqlConnection(connectionString);
		}
		public void AddWatchlist(int userId)
		{
			var conn = GetConnection();
			string sql = @"INSERT INTO [WatchList] (UserId)
						   VALUES (@userId)";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
		public int GetWatchlistIdForUser(int userId)
		{
			var conn = GetConnection();
			string sql = @"SELECT WatchlistId FROM WatchList
						   WHERE UserId = @userId";
			SqlCommand cmd = new SqlCommand(sql,conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			conn.Open(); 
			int watchlistId = int.Parse(cmd.ExecuteScalar().ToString());	
			conn.Close();
			return watchlistId;
		}
		public void AddContentToWatchlist(int contentId, int userId)
		{
			var conn = GetConnection();
			string sql = @"INSERT INTO [WatchListContent] (WatchlistId, ContentId)
						   VALUES (@watchlistId, @contentId)";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@watchlistId", GetWatchlistIdForUser(userId));
			cmd.Parameters.AddWithValue("@contentId", contentId);
			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
		public Watchlist GetWatchlistForUser(int userId)
		{
			List<Content> contents = new List<Content>();
			int watchlistID = 0;
			var conn = GetConnection();
			string sql = @"SELECT wc.WatchlistId, wc.ContentId
						   FROM [User] u
						   JOIN WatchList w ON u.Id = w.UserId
						   JOIN WatchListContent wc ON w.WatchlistId = wc.WatchlistId
						   WHERE u.Id = @userId";
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			conn.Open();
			var dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				watchlistID = (int)dr[0];
				contents.Add(contentDbHelper.GetContent((int)dr[1]));
			}
			conn.Close();
			return new Watchlist(watchlistID, userId, contents.ToArray());
		}
		public bool ContentIsAddedByUser(int userId, int contentId)
		{
			var conn = GetConnection();
			string sql = @"SELECT COUNT(*) AS Count
						   FROM WatchList wl
						   JOIN WatchlistContent wlc ON wl.WatchlistId = wlc.WatchlistId
						   WHERE wl.UserId = @userId AND wlc.ContentId = @contentId";

			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@contentId", contentId);
			cmd.Parameters.AddWithValue("@userId", userId);

			conn.Open();
			int watchlistCount = (int)cmd.ExecuteScalar();
			conn.Close();

			return watchlistCount > 0;
		}
		public void RemoveContentFromWatchlist(int userId, int contentId)
		{
			var conn = GetConnection();
			string sql = @"DELETE FROM WatchlistContent
						   WHERE WatchlistId = 
						   (SELECT WatchlistId
						   FROM WatchList
						   WHERE UserId = @userId)
						   AND ContentId = @contentId";

			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@userId", userId);
			cmd.Parameters.AddWithValue("@contentId", contentId);

			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
		public Content[] GetTopContent()
		{
			List<Content> TopContent = new List<Content>();
			List<int> topContentIDs = new List<int>();
			var conn = GetConnection();
			string sql = @"SELECT TOP 3 wc.ContentId, COUNT(wc.ContentId) AS WatchlistCount
						   FROM WatchlistContent wc
						   GROUP BY wc.ContentId
						   ORDER BY WatchlistCount DESC";
			SqlCommand cmd = new SqlCommand(sql,conn);
			conn.Open();
			var dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				topContentIDs.Add((int)dr[0]);
			}
			conn.Close();

			foreach(int contentId in  topContentIDs)
			{
				TopContent.Add(contentDbHelper.GetContent(contentId));
			}
			return TopContent.ToArray();
        }
	}
}
