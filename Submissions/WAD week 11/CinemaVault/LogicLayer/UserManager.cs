using DataLayer;
using DataLayer.Entitys;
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
        public void AddUser(User user)
        {
            userDbHelper.AddUser(user);
        }
        public void UpdateUser(int id, string username, string email, string firstname, string lastname, string description)
        {
            userDbHelper.UpdateUser(id, username, email, firstname, lastname, description, false);//preferencesEnabled);
        }
        public User GetUser(int id)
        {
            return userDbHelper.GetUser(id);
        }
        public User GetSessionUser()
        {
            return this.sessionUser;
        }
        public bool IsLoggedIn()
        {
            return this.sessionUser != null;
        }
        public User? Login(string username, string password)
        {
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
            return userDbHelper.GetAllUserNamesExceptUser(userId);
        }

        public void RemoveUser(User user)
        {
            userDbHelper.RemoveUser(user);
        }

        public void UpdatePreferences(int userId, bool preferencesEnebeld, List<string> checkGenres)
        {
            userDbHelper.updatePreferences(userId, preferencesEnebeld, checkGenres);
        }
        public bool UserCheck(int id, string username, string email, string firstname, string lastname, string description)
        {
            if(username == string.Empty || username.Length > 100 || this.userNameCheck(id, username))
                return false;
            else if(email == string.Empty || email.Length > 100 || isValidEmail(email))
                return false;
            else if(firstname == string.Empty || firstname.Length > 50)
                return false;
            else if(lastname == string.Empty || lastname.Length > 50)
                return false;
            else if(description == string.Empty ||  description.Length > 2000)
                return false;
            return true;
        }
        public bool CheckIfEmailIsValid(string email)
        {
            return isValidEmail(email);
        }
        private bool userNameCheck(int id, string username)
        {
            if(this.GetAllUserNamesExceptUser(id).Contains(username))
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
