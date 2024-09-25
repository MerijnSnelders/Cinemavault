using DataLayer;
using DataLayer.Entitys;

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
        public void UpdateUser(int id, string email)
        {
            userDbHelper.UpdateUser(id, email);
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

        public void RemoveUser(User user)
        {
            userDbHelper.RemoveUser(user);
        }
    }
}
