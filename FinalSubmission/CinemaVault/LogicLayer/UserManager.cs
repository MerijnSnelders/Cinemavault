using DataLayer;
using DataLayer.Entitys;
using System.Data;
using System.Text.RegularExpressions;

namespace LogicLayer
{
    public class UserManager
    {
        private readonly IUserDbHelper userDbHelper;
        private User sessionUser;
        public UserManager(IUserDbHelper userDbHelper) 
        {
            this.userDbHelper = userDbHelper;
        }
        public void AddUser(User? user)
        {
            if(user == null)
            {
                throw new ArgumentNullException("user is null");
            }
            UserCheck(user.Id, user.Username, user.Email, user.Firstname, user.Lastname, user.Description, true);
            userDbHelper.AddUser(user);
        }
        public void UpdateUser(int id, string username, string email, string firstname, string lastname, string description, bool preferencesEnabled)
        {
            UserCheck(id, username, email, firstname, lastname, description, false);
            userDbHelper.UpdateUser(id, username, email, firstname, lastname, description, preferencesEnabled);       
        }
        public User GetUser(int id)
        {
            if(id == 0)
            {
                throw new Exception("Id is zero");
            }
            if(id < 0)
            {
                throw new Exception("Id can't be negetive");
            }
            return userDbHelper.GetUser(id);
        }
        public User? Login(string username, string password)
        {
            if(username == null)
            {
                throw new ArgumentNullException("username is null");
            }
            if(password == null)
            {
                throw new ArgumentNullException("password is null");
            }

            User user = null;
            foreach (var User in this.GetAllUsers())
            {
                if (User.Username == username)
                {
                    user = User;
                }
            }
            if (user == null) return null;

            var isPasswordValid = user.IsPasswordCorrect(password);

            if (!isPasswordValid) return null;
            this.sessionUser = user;

            return user;
        }
        public User[] GetAllUsers() 
        {
            return userDbHelper.GetAllUsers();
        }

        public string[] GetAllUserNames()
        {
            return userDbHelper.GetAllUserNames();
        }
        public string[] GetAllUserNamesExceptUser(int userId)
        {
            if(userId == 0)
            {
                throw new ArgumentOutOfRangeException("userId can't be zero");
            }
            if(userId < 0)
            {
                throw new ArgumentOutOfRangeException("Id can't be negetive");
            }
            return userDbHelper.GetAllUserNamesExceptUser(userId);
        }

        public void RemoveUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user is null");
            }
            UserCheck(user.Id, user.Username, user.Email, user.Firstname, user.Lastname, user.Description, false);
            //userDbHelper.RemoveUser(user);
        }

        public void UpdatePreferences(int userId, bool preferencesEnebeld, List<string> checkGenres)
        {
            if (userId == 0)
            {
                throw new ArgumentOutOfRangeException("userId can't be zero");
            }
            if (userId < 0)
            {
                throw new ArgumentOutOfRangeException("Id can't be negetive");
            }
            if(checkGenres == null)
            {
                throw new ArgumentNullException("checked genres can't be null");
            }
            userDbHelper.updatePreferences(userId, preferencesEnebeld, checkGenres);
        }
        public void UserCheck(int id, string username, string email, string firstname, string lastname, string description, bool userBeingAdded)
        {
            if(username == string.Empty)
            {
                throw new ArgumentNullException("username is null");
            }
            if(username.Length > 100)
            {
                throw new ArgumentOutOfRangeException("Username lenght is to long");
            }
            if (!userBeingAdded)
            {
                if (this.userNameCheck(id, username))
                {
                    throw new ArgumentOutOfRangeException("Username already exists");
                }
            }
            if(email == string.Empty)
            {
                throw new ArgumentNullException("email is null");
            }
            if (email.Length > 100)
            {
                throw new ArgumentOutOfRangeException("email lenght is to long");
            }
            if (this.isValidEmail(email))
            {
                throw new ArgumentOutOfRangeException("email is inavlid");
            }
            if (firstname == string.Empty)
            {
                throw new ArgumentNullException("firstname is null");
            }
            if (firstname.Length > 50)
            {
                throw new ArgumentOutOfRangeException("firstname lenght is to long");
            }
            if (lastname == string.Empty)
            {
                throw new ArgumentNullException("lastname is null");
            }
            if (lastname.Length > 50)
            {
                throw new ArgumentOutOfRangeException("lastname lenght is to long");
            }
            if (description == string.Empty)
            {
                throw new ArgumentNullException("description is null");
            }
            if (description.Length > 2000)
            {
                throw new ArgumentOutOfRangeException("description lenght is to long");
            }

        }
        public bool CheckIfEmailIsValid(string email)
        {
            if (email == null)
            {
                throw new ArgumentNullException("email is null");
            }
            return isValidEmail(email);
        }
        public bool userNameChecktest(int id, string username)
        {
            return userNameCheck(id, username);
        }
        private bool userNameCheck(int id, string username)
        {
            if (this.GetAllUserNamesExceptUser(id).Contains(username))
                return true;
            return false;
        }
        private bool isValidEmail(string email)
        {
            Regex regexEmail = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", RegexOptions.IgnoreCase);
            bool t = regexEmail.IsMatch(email);
            bool v = t;
            return !regexEmail.IsMatch(email);
        }
    }
}
