using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class ReviewDbHelper : IReviewDbHelper
    {
		private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
		private IUserDbHelper userDbHelper;
		public ReviewDbHelper(IUserDbHelper userDbHelper)
		{
			this.userDbHelper = userDbHelper;
		}
		public SqlConnection GetConnection()
		{
			return new SqlConnection(connectionString);
		}
		public void AddReview(Review review)
        {
			var conn = GetConnection();
			string sql = @"INSERT INTO [Review] (ContentId, UserId, Comment, ReviewDate, IsFlagged) 
                           VALUES (@contentId, @userId, @comment, @reviewData, @isFlagged)";
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@contentId", review.ContentId);
			cmd.Parameters.AddWithValue("@userId", review.User.Id);
			cmd.Parameters.AddWithValue("@comment", review.Comment);
			cmd.Parameters.AddWithValue("@reviewData", review.ReviewDate.Date);
			cmd.Parameters.AddWithValue("@isFlagged", false);

			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
        public void RemoveReview(Review review)
        {
			var conn = GetConnection();
			string sql = @"DELETE FROM [Review]
                           WHERE Id = @id";

			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@id", review.ReviewId);

			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
        public void UpdateReview(int reviewId, string comment)
        {
			var conn = GetConnection();
			string sql = @"UPDATE [Review] SET Comment = @comment
                           WHERE Id = @id";
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@id", reviewId);
			cmd.Parameters.AddWithValue("@comment", comment);

			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
        public Review[] GetReviewsByContentId(int contentId)
        {
			List<Review> reviews = new List<Review>();
			var conn = GetConnection();
			string sql = @"SELECT Id, ContentId, UserId, Comment, ReviewDate, IsFlagged 
                           FROM [Review] WHERE ContentId = @contentId";
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@contentId", contentId);

			conn.Open();
			var dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				reviews.Add(new Review(
					(int)dr[0],
					(int)dr[1],
					userDbHelper.GetUser((int)dr[2]),
					dr[3].ToString(),
					DateTime.Parse(dr[4].ToString()),
					(bool)dr[5]));
			}
			conn.Close();
			return reviews.ToArray();
        }
		public Review[] GetReviewsByUserId(int userId)
		{
			List<Review> reviews = new List<Review>();
			var conn = GetConnection();
			string sql = @"SELECT Id, ContentId, UserId, Comment, ReviewDate, IsFlagged 
                           FROM [Review] WHERE UserId = @userId";
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@userId", userId);

			conn.Open();
			var dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				reviews.Add(new Review(
					(int)dr[0],
					(int)dr[1],
					userDbHelper.GetUser((int)dr[2]),
					dr[3].ToString(),
					DateTime.Parse(dr[4].ToString()),
					(bool)dr[5]));
			}
			conn.Close();
			return reviews.ToArray();
		}
		public void FlagReview(Review review)
		{
			var conn = GetConnection();
			string sql = @"UPDATE [Review] SET IsFlagged = @isFlagged
						   WHERE Id = @id";

			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@id", review.ReviewId);
			cmd.Parameters.AddWithValue("@isFlagged", true);

			conn.Open();
			cmd.ExecuteNonQuery();
			conn.Close();
		}
    }
}
