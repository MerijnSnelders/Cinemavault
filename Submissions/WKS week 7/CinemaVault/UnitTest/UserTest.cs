using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class UserTest
    {
        [TestMethod]
        public void User_Constructor_InitializesCorrectly()
        {
            // Arrange
            int id = 1;
            string username = "testuser";
            string password = "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f";
            string email = "test@example.com";
            string firstname = "John";
            string lastname = "Doe";
            string description = "This is a test user.";

            // Act
            User user = new User(id, username, password, email, firstname, lastname, description);

            // Assert
            Assert.AreEqual(id, user.Id);
            Assert.AreEqual(username, user.Username);
            Assert.AreEqual(password, user.Password); 
            Assert.AreEqual(email, user.Email);
            Assert.AreEqual(firstname, user.Firstname);
            Assert.AreEqual(lastname, user.Lastname);
            Assert.AreEqual(description, user.Description);
        }

        [TestMethod]
        public void User_HashPassword_ReturnsHashedPassword()
        {
            // Arrange
            string password = "password123";
            User user = new User(1, "testuser", password, "test@example.com", "John", "Doe", "Test user");

            // Act
            string hashedPassword = user.HashPassword(password);

            
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                string expectedHashedPassword = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();

                // Assert
                Assert.AreEqual(expectedHashedPassword, hashedPassword);
            }
        }

        [TestMethod]
        public void User_IsPasswordCorrect_ReturnsTrue_ForCorrectPassword()
        {
            // Arrange
            string password = "password123";
            User user = new User(1, "testuser", "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f", "test@example.com", "John", "Doe", "Test user"); // Pre-hashed value of "password123"

            // Act
            bool isPasswordCorrect = user.IsPasswordCorrect(password);

            // Assert
            Assert.IsTrue(isPasswordCorrect);
        }

        [TestMethod]
        public void User_IsPasswordCorrect_ReturnsFalse_ForIncorrectPassword()
        {
            // Arrange
            string password = "wrongpassword";
            User user = new User(1, "testuser", "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f", "test@example.com", "John", "Doe", "Test user"); // Pre-hashed value of "password123"

            // Act
            bool isPasswordCorrect = user.IsPasswordCorrect(password);

            // Assert
            Assert.IsFalse(isPasswordCorrect);
        }
    }
}
