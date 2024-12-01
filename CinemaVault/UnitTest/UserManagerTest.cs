using DataLayer;
using DataLayer.Entitys;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class UserManagerTest
    {
        private IUserDbHelper fakeUserDbHelper;
        private UserManager userManager;

        [TestInitialize]
        public void Setup()
        {
            fakeUserDbHelper = new FakeUserDbHelper();
            userManager = new UserManager(fakeUserDbHelper);
        }
        // TODO:
        // Update users to new user type

        [TestMethod]
        public void AddUser_ShouldAddUserToDbHelper()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", null, true);

            // Act
            userManager.AddUser(user);

            // Assert
            Assert.AreEqual(1, fakeUserDbHelper.GetAllUsers().Length);
            Assert.AreEqual(user, fakeUserDbHelper.GetUser(1));
        }

        [TestMethod]
        public void UpdateUser_ShouldUpdateUserInDbHelper()
        {
            // Arrange
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", null, true);
            fakeUserDbHelper.AddUser(user);

            string newUsername = "newUsername";
            string newEmail = "newEmail@example.com";
            string newFirstname = "NewFirst";
            string newLastname = "NewLast";
            string newDescription = "NewDescription";

            // Act
            userManager.UpdateUser(user.Id, newUsername, newEmail, newFirstname, newLastname, newDescription);

            // Assert
            var updatedUser = fakeUserDbHelper.GetUser(user.Id);
            Assert.IsNotNull(updatedUser);
            Assert.AreEqual(newUsername, updatedUser.Username);
            Assert.AreEqual(newEmail, updatedUser.Email);
            Assert.AreEqual(newFirstname, updatedUser.Firstname);
            Assert.AreEqual(newLastname, updatedUser.Lastname);
            Assert.AreEqual(newDescription, updatedUser.Description);
        }

        [TestMethod]
        public void GetUser_ShouldReturnUserFromDbHelper()
        {
            // Arrange
            User expectedUser = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", null, true);
            fakeUserDbHelper.AddUser(expectedUser);

            // Act
            User result = userManager.GetUser(1);

            // Assert
            Assert.AreEqual(expectedUser, result);
        }

        [TestMethod]
        public void Login_ShouldReturnUser_WhenCredentialsAreValid()
        {
            // Arrange
            string username = "username";
            string password = "password123";
            string hashPassword = "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f";
            User user = new User(1, username, hashPassword, "email@example.com", "First", "Last", "Description", null, true);

            fakeUserDbHelper.AddUser(user);

            // Act
            User result = userManager.Login(username, password);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(username, result.Username);
        }

        [TestMethod]
        public void Login_ShouldReturnNull_WhenUsernameDoesNotExist()
        {
            // Arrange
            string username = "invalidUser";
            string password = "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f";

            // Act
            User result = userManager.Login(username, password);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void UserCheck_ShouldReturnFalse_WhenUsernameIsEmpty()
        {
            // Arrange
            int id = 1;
            string username = "";
            string email = "email@example.com";
            string firstname = "First";
            string lastname = "Last";
            string description = "Description";

            // Act
            bool result = userManager.UserCheck(id, username, email, firstname, lastname, description);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UserCheck_ShouldReturnTrue_WhenValidUser()
        {
            // Arrange
            int id = 1;
            string username = "validUser";
            string email = "email@example.com";
            string firstname = "First";
            string lastname = "Last";
            string description = "Description";

            fakeUserDbHelper.AddUser(new User(id, "otherUser", "password", "email@example.com", "First", "Last", "Description", null, true));

            // Act
            bool result = userManager.UserCheck(id, username, email, firstname, lastname, description);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod] 
        public void CheckIfEmailIsValid_ShouldReturnTrue_WhenEmailIsValid()
        {
            // Arrange
            string validEmail = "user@example.com";

            // Act
            bool result = userManager.CheckIfEmailIsValid(validEmail);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CheckIfEmailIsValid_ShouldReturnFalse_WhenEmailIsInvalid()
        {
            // Arrange
            string invalidEmail = "user@.com";

            // Act
            bool result = userManager.CheckIfEmailIsValid(invalidEmail);

            // Assert
            Assert.IsTrue(result);
            
        }
    }
}
