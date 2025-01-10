using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DataLayer
{
    public class FakeUserDbHelper : IUserDbHelper
    {
        private List<User> users;

        public FakeUserDbHelper()
        {
            users = new List<User>();
        }

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void UpdateUser(int id, string username, string email, string firstname, string lastname, string description, bool preferencesEnabled)
        {

            for(int i = 0; i < users.Count; i++)
            {
                if (users[i].Id == id)
                {
                    User updatedUser = new User(
                        users[i].Id,
                        username,
                        users[i].Password,
                        email,
                        firstname,
                        lastname,
                        description,
                        null,
                        preferencesEnabled);

                    users[i] = updatedUser;
                    break;
                }
            }
        }

        public User GetUser(int id)
        {
            User Founduser = null;
            foreach (User user in users)
            {
                if(user.Id == id) 
                    Founduser = user;
            }
            return Founduser;
        }

        public User[] GetAllUsers()
        {
            return users.ToArray();
        }

        public string[] GetAllUserNames()
        {
            List<string> names = new List<string>();
            foreach (User user in users)
            {
                names.Add(user.Username);
            }
            return names.ToArray();
        }

        public string[] GetAllUserNamesExceptUser(int userId)
        {
            List<string> names = new List<string>();
            foreach (User user in users)
            {
                if(userId != user.Id)
                    names.Add(user.Username);
            }
            return names.ToArray();
        }

        public void RemoveUser(User user)
        {
            users.Remove(user);
        }
        public string[] GetUserPreferences(int userId)
        {
            return null;
        }
        public void updatePreferences(int userId, bool PreferencesEnabled, List<string> genres)
        {
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Id == userId)
                {
                    User updatedUser = new User(
                        users[i].Id,
                        users[i].Username,
                        users[i].Password,
                        users[i].Email,
                        users[i].Firstname,
                        users[i].Lastname,
                        users[i].Description,
                        genres.ToArray(),
                        PreferencesEnabled);

                    users[i] = updatedUser;
                    break;
                }
            }
        }
    }
}
