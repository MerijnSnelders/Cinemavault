using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata;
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
            string sql = @"INSERT INTO [User] (Username, Password, Email, FirstName, LastName, Description, PreferencesEnabled) 
                           VALUES (@username, @password, @email, @firstName, @lastName, @description, @preferencesEnabled)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@firstName", user.Firstname);
            cmd.Parameters.AddWithValue("@lastName", user.Lastname);
            cmd.Parameters.AddWithValue("@description", user.Description);
            cmd.Parameters.AddWithValue("@preferencesEnabled", user.PreferencesEnabled);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void UpdateUser(int id, string username, string email, string firstname, string lastname, string description, bool preferencesEnabled)
        {
            var conn = GetConnection();
            string sql = @"UPDATE [User] SET Username = @username, Email = @email, FirstName = @firstname, LastName = @lastname, Description = @description, PreferencesEnabled = @preferencesEnabled
                           WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@firstname", firstname);
            cmd.Parameters.AddWithValue("@lastname", lastname);
            cmd.Parameters.AddWithValue("@description", description);
            cmd.Parameters.AddWithValue("@preferencesEnabled", preferencesEnabled);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public User GetUser(int id)
        {
            var conn = GetConnection();
            User user = null;

            string sql = @"SELECT Id, Username, Password, Email, FirstName, LastName, Description, PreferencesEnabled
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
                    dr[3].ToString(),
                    dr[4].ToString(),
                    dr[5].ToString(),
                    dr[6].ToString(),
                    GetUserPreferences(id),
                    (bool)dr[7]);
                user = foundUser;
            }
            conn.Close();

            return user;
        }
        public User[] GetAllUsers()
        {
            List<User> foundUsers = new List<User>();
            var conn = GetConnection();

            string sql = @"SELECT Id, Username, Password, Email, FirstName, LastName, Description, PreferencesEnabled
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
                    dr[3].ToString(),
                    dr[4].ToString(),
                    dr[5].ToString(),
                    dr[6].ToString(),
                    GetUserPreferences((int)dr[0]),
                    (bool)dr[7]));
            }
            conn.Close();

            return foundUsers.ToArray();
        }
        public string[] GetAllUserNames()
        {
            List<string> foundUserNames = new List<string>();
            var conn = GetConnection();

            string sql = @"SELECT Username 
                           FROM [User]";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                foundUserNames.Add(dr[0].ToString());
            }
            conn.Close();

            return foundUserNames.ToArray();
        }

        public string[] GetAllUserNamesExceptUser(int userId)
        {
            List<string> foundUserNames = new List<string>();
            var conn = GetConnection();

            string sql = @"SELECT Username 
                           FROM [User]
                           WHERE Id != @id";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", userId);

            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                foundUserNames.Add(dr[0].ToString());
            }
            conn.Close();

            return foundUserNames.ToArray();
        }

        //public void RemoveUser(User user)
        //{
        //    var conn = GetConnection();
        //    string sql = @"DELETE FROM [User]
        //                   WHERE Id = @id";
        //    SqlCommand cmd = new SqlCommand(sql, conn);

        //    cmd.Parameters.AddWithValue("@id", user.Id);

        //    conn.Open();
        //    cmd.ExecuteNonQuery();
        //    conn.Close();
        //}
        public string[] GetUserPreferences(int userId)
        {
            List<string> genrePreferences = new List<string>();
            var conn = GetConnection();
            string sql = @"SELECT Genre FROM Preferences
                           WHERE UserId = @userId";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            conn.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                genrePreferences.Add(dr[0].ToString());
            }
            conn.Close();
            return genrePreferences.ToArray();
        }
        public void updatePreferences(int userId, bool PreferencesEnabled, List<string> genres)
        {
            var conn = GetConnection();
            string sql;
            SqlCommand cmd;

            if (PreferencesEnabled)
            {
                if(genres.Count != 0)
                {
                    sql = @"DELETE FROM Preferences 
                            WHERE UserId = @userId";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                foreach (string genre in genres)
                {
                    sql = @"INSERT INTO Preferences (UserId, Genre)
                        VALUES (@userId, @genre)";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@genre", genre);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            sql = @"UPDATE [User] SET PreferencesEnabled = @preferencesEnabled
                    WHERE Id = @userId";
            cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@preferencesEnabled", PreferencesEnabled);
            cmd.Parameters.AddWithValue("@userId", userId);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
                
        }
    }
}
