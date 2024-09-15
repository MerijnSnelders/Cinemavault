using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class UserDbHelper : IUserDbHelper
    {
        private static readonly string connectionString = "Server=mssqlstud.fhict.local;Database=dbi512755_cinema;User Id=dbi512755_cinema;Password=Merijn2005;";
        public UserDbHelper() { }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public void AddUser(User user)
        {
            var conn = GetConnection();
            string sql = @"INSERT INTO [User] (Username, Password, Email) 
                           VALUES (@username, @password, @email)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@email", user.Email);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void UpdateUser(int id, string email)
        {
            var conn = GetConnection();
            string sql = @"UPDATE [User] SET Email = @email
                           WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@email", email);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public User GetUser(int id)
        {
            var conn = GetConnection();
            User user = null;

            string sql = @"SELECT Id, Username, Password, Email 
                            FROM [User] WHERE Id = @id";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                User foundUser = new User(
                    (int)dr[0],
                    dr[1].ToString(),
                    dr[2].ToString(),
                    dr[3].ToString());
                user = foundUser;
            }
            conn.Close();

            return user;
        }
        public User[] GetAllUsers()
        {
            List<User> foundUsers = new List<User>();
            var conn = GetConnection();

            string sql = @"SELECT Id, Username, Password, Email 
                           FROM [User]";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                foundUsers.Add(new User(
                    (int)dr[0],
                    dr[1].ToString(),
                    dr[2].ToString(),
                    dr[3].ToString()));
            }
            conn.Close();

            return foundUsers.ToArray();
        }
    }
}
