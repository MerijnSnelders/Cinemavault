using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public class User
    {
        private int id;
        private string username;
        private string password;
        private string email;
        private string firstname;
        private string lastname;
        private string description;
        private string[] genrePreferences;
        private bool preferencesEnebled;
        public User(int id, string username, string password, string email, string firstname, string lastname, string description, string[] genrePreferences, bool preferencesEnebled)
        {
            this.id = id;
            this.username = username;
            this.password = password;
            this.email = email;
            this.firstname = firstname;
            this.lastname = lastname;
            this.description = description;
            this.genrePreferences = genrePreferences;
            this.preferencesEnebled = preferencesEnebled;
        }
        public int Id { get { return id; } }
        public string Username { get { return username; } }
        public string Password { get { return password; } }
        public string Email { get { return email; } }
        public string Firstname { get { return firstname;} }
        public string Lastname { get { return lastname;} }
        public string Description { get { return description; } }
        public string[] GenrePreferences { get { return genrePreferences; } }
        public bool PreferencesEnabled { get {  return preferencesEnebled; } }
        public string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();

            byte[] hashedBytes = sha256
                .ComputeHash(Encoding.UTF8.GetBytes(password));

            string hashedPassword = BitConverter
                .ToString(hashedBytes)
                .Replace("-", "")
                .ToLower();

            return hashedPassword;
        }
        public bool IsPasswordCorrect(string inputPassword)
        {
            return HashPassword(inputPassword) == this.password;
        }
    }
}
