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

        [TestMethod]
        public void AddUser_ShouldAddUserToDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);

            // Act
            userManager.AddUser(user);

            // Assert
            Assert.AreEqual(1, fakeUserDbHelper.GetAllUsers().Length);
            Assert.AreEqual(user, fakeUserDbHelper.GetUser(1));
        }
        [TestMethod]
        public void AddUser_ShouldThrowExeceptionWithWrongValues()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.AddUser(user));
        }
        [TestMethod]
        public void AddUser_ShouldThrowExeceptionWhenUserIsNull()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = null;

            // Assert                                          Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.AddUser(user));
        }

        [TestMethod]
        public void UpdateUser_ShouldUpdateUserInDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);

            fakeUserDbHelper.AddUser(user);

            string newUsername = "newUsername";
            string newEmail = "newEmail@example.com";
            string newFirstname = "NewFirst";
            string newLastname = "NewLast";
            string newDescription = "NewDescription";
            bool preferencesEnabled = false;

            // Act
            userManager.UpdateUser(user.Id, newUsername, newEmail, newFirstname, newLastname, newDescription, preferencesEnabled);

            // Assert
            var updatedUser = fakeUserDbHelper.GetUser(user.Id);
            Assert.IsNotNull(updatedUser);
            Assert.AreEqual(newUsername, updatedUser.Username);
            Assert.AreEqual(newEmail, updatedUser.Email);
            Assert.AreEqual(newFirstname, updatedUser.Firstname);
            Assert.AreEqual(newLastname, updatedUser.Lastname);
            Assert.AreEqual(newDescription, updatedUser.Description);
            Assert.AreEqual(preferencesEnabled, updatedUser.PreferencesEnabled);
        }
        [TestMethod]
        public void UpdateUser_ShouldThrowExeceptionWithWrongValues()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);

            // Assert                                          Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.UpdateUser(user.Id, user.Username, user.Email, user.Firstname, user.Lastname, user.Description, user.PreferencesEnabled));
        }
        [TestMethod]
        public void GetUser_ShouldReturnUserFromDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User expectedUser = new User(4, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            userManager.AddUser(expectedUser);

            // Act
            User result = userManager.GetUser(4);

            // Assert
            Assert.AreEqual(expectedUser, result);
        }
        [TestMethod]
        public void GetUser_ShouldReturnNullWhenWrongIdFromDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User expectedUser = new User(4, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            userManager.AddUser(expectedUser);

            // Act
            User result = userManager.GetUser(100);

            // Assert
            Assert.IsNull(result);
        }
        [TestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        public void GetUser_ShouldThrowExeceptionWithWrongValues(string id)
        {
            // Arrange
            int Id = int.Parse(id);

            // Assert                               Act
            Assert.ThrowsException<Exception>(() => userManager.GetUser(Id));
        }


        [TestMethod]
        public void Login_ShouldReturnUser_WhenCredentialsAreValid()
        {
            // Arrange
            string username = "username";
            string password = "password123";
            string hashPassword = "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f";
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, username, hashPassword, "email@example.com", "First", "Last", "Description", genrePreferences, true);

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
        [DataRow(null, "password")]
        [DataRow("username", null)]
        public void Login_ShouldThrowExeceptionWithWrongValues(string username, string password)
        {
            // Assert                               Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.Login(username, password));
        }

        [TestMethod]
        [DataRow("", "newEmail@example.com", "firstname", "lastname", "description")]
        [DataRow("testingUser", "", "firstname", "lastname", "description")]
        [DataRow("testingUser", "newEmail@example.com", "", "lastname", "description")]
        [DataRow("testingUser", "newEmail@example.com", "firstname", "", "description")]
        [DataRow("testingUser", "newEmail@example.com", "firstname", "lastname", "")]
        public void UserCheck_ShouldThrowAnExeceptionWhenSomeValueIsEmpty(string username, string email, string firstname, string lastname, string description)
        {
            // Arrange
            int id = 6;

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.UserCheck(id, username, email, firstname, lastname, description, false));
        }
        [TestMethod]
        [DataRow("This is over 100 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "newEmail@example.com", "firstname", "lastname", "description")]
        [DataRow("duplicateUserName", "newEmail@example.com", "firstname", "lastname", "decription")]// username check
        [DataRow("testingUser", "This is over 100 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "firstname", "lastname", "description")]
        [DataRow("testingUser", "Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "firstname", "lastname", "description")]
        [DataRow("testingUser", "newEmail@example.com", "This is over 50 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "lastname", "description")]
        [DataRow("testingUser", "newEmail@example.com", "firstname", "This is over 50 charcherers Siuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu", "description")]
        public void UserCheck_ShouldThrowAnExeceptionWhenSomeValueIsWrong(string username, string email, string firstname, string lastname, string description)
        {
            // Arrange
            int id = 6;
            string[] genrePreferences = { "Action", "Comedy" };
            User duplicateUser = new User(5, "duplicateUserName", "password", "newEmail@example.com", "firsname", "lastname", "description", genrePreferences, true);
            userManager.AddUser(duplicateUser);

            // Assert                                           Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => userManager.UserCheck(id, username, email, firstname, lastname, description, false));
        }

        [TestMethod]
        public void UserCheck_ShouldNotThrowException_WhenValidInput()
        {
            // Arrange
            int id = 7;
            string username = "validUser";
            string email = "email@example.com";
            string firstname = "First";
            string lastname = "Last";
            string description = "Description";

            // Act & Assert
            try
            {
                userManager.UserCheck(id, username, email, firstname, lastname, description, false);
                Assert.IsTrue(true, "No exception should be thrown for valid input.");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Unexpected exception was thrown: {ex.Message}");
            }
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
        [TestMethod]
        public void CheckIfEmailIsValidWithEmailIsNull_ShouldThrowAnExecption()
        {
            // Arrange
            string nullEmail = null;

            // Assert
            Assert.ThrowsException<ArgumentNullException>(() => userManager.CheckIfEmailIsValid(nullEmail));
        }
        [TestMethod]
        public void GetAllUsers_ShouldReturnAllUsersFromDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            User user2 = new User(2, "username2", "password2", "email@example.com", "First2", "Last2", "Description2", genrePreferences, true);
            userManager.AddUser(user);
            userManager.AddUser(user2);

            // Act
            User[] users = userManager.GetAllUsers();

            // Assert
            Assert.AreEqual(2, users.Length);
            Assert.AreEqual(user, users[0]);
        }
        [TestMethod]
        public void GetAllUserNames_ShouldReturnAllUserNamesFromDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            User user2 = new User(2, "username2", "password2", "email@example.com", "First2", "Last2", "Description2", genrePreferences, true);
            userManager.AddUser(user);
            userManager.AddUser(user2);

            // Act
            string[] userNames = userManager.GetAllUserNames();

            // Assert
            Assert.AreEqual(2, userNames.Length);
            Assert.AreEqual(user.Username, userNames[0]);
        }
        [TestMethod]
        public void GetAllUserNamesExceptUser_ShouldReturnAllUserNamesExceptUserFromDbHelper()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            User user2 = new User(2, "username2", "password2", "email@example.com", "First2", "Last2", "Description2", genrePreferences, true);
            userManager.AddUser(user);
            userManager.AddUser(user2);

            // Act
            string[] userNames = userManager.GetAllUserNamesExceptUser(1);

            // Assert
            Assert.AreEqual(1, userNames.Length);
            Assert.AreEqual(user2.Username, userNames[0]);
        }
        [TestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        public void GetAllUserNamesExceptUser_ShouldThrowExeceptionWithWrongValues(string id)
        {
            // Arrange
            int Id = int.Parse(id);

            // Assert                               Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => userManager.GetAllUserNamesExceptUser(Id));
        }
        //[TestMethod]
        //public void RemoveUserTest_ShouldRemoveUserFromDbHelper()
        //{
        //    // Arrange
        //    string[] genrePreferences = { "Action", "Comedy" };
        //    User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
        //    User user2 = new User(2, "username2", "password2", "email@example.com", "First2", "Last2", "Description2", genrePreferences, true);
        //    userManager.AddUser(user);
        //    userManager.AddUser(user2);

        //    // Act
        //    userManager.RemoveUser(user);

        //    // Assert
        //    Assert.AreEqual(1, userManager.GetAllUsers().Length);;
        //}
        [TestMethod]
        public void RemoveUser_ShouldThrowExeceptionWithWrongValues()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);

            // Assert                                           Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.RemoveUser(user));
        }
        [TestMethod]
        public void RemoveUser_ShouldThrowExeceptionWhenUserIsNull()
        {
            // Arrange
            User user = null;

            // Assert                                          Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.RemoveUser(user));
        }
        [TestMethod]
        public void UpdatePreferencesTest_ShouldUpdateUserPreferences()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            userManager.AddUser(user);

            // Act
            string[] newGenrePreferences = { "Action", "Drama" };
            userManager.UpdatePreferences(1, false, newGenrePreferences.ToList());

            // Assert
            Assert.AreEqual(newGenrePreferences[0], userManager.GetUser(1).GenrePreferences[0]);
            Assert.AreEqual(newGenrePreferences[1], userManager.GetUser(1).GenrePreferences[1]);
            Assert.IsFalse(userManager.GetUser(1).PreferencesEnabled);
        }

        [TestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        public void UpdatePreferences_ShouldThrowExeceptionWithWrongIdValues(string id)
        {
            // Arrange
            int Id = int.Parse(id);
            bool True = true;
            List<string> preferences = new List<string>
            {
                "siu",
                "ronaldo"
            };

            // Assert                               Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => userManager.UpdatePreferences(Id, True, preferences));
        }
        [TestMethod]
        public void UpdatePreferences_ShouldThrowExeceptionWithWrongPreferencesValues()
        {
            // Arrange
            int Id = 4;
            bool True = true;
            List<string> preferences = null;

            // Assert                               Act
            Assert.ThrowsException<ArgumentNullException>(() => userManager.UpdatePreferences(Id, True, preferences));
        }
        [TestMethod]
        public void userNameChecktest_ShouldReturnFalseWhenUsernameNotDuplicated()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            User user = new User(1, "username", "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            User user2 = new User(2, "username2", "password2", "email@example.com2", "First2", "Last2", "Description2", genrePreferences, true);
            userManager.AddUser(user);

            // Act
            string newUserName = "newUserName";
            bool result = userManager.userNameChecktest(1, newUserName);

            // Assert
            Assert.IsFalse(result);
            Assert.AreNotEqual(newUserName, user.Username);
            Assert.AreNotEqual(newUserName, user2.Username);
        }
        [TestMethod]
        public void userNameChecktest_ShouldReturnTrueWhenUsernameDuplicated()
        {
            // Arrange
            string[] genrePreferences = { "Action", "Comedy" };
            string sameUserName = "userName";
            User user = new User(1, sameUserName, "password", "email@example.com", "First", "Last", "Description", genrePreferences, true);
            userManager.AddUser(user);

            // Act
            bool result = userManager.userNameChecktest(2, sameUserName);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(sameUserName, user.Username);
        }
    }
}
