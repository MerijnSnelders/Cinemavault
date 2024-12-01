using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IUserDbHelper
    {
        public void AddUser(User user);
        public void UpdateUser(int id, string username, string email, string firstname, string lastname, string description, bool preferencesEnabled);
        public User GetUser(int id);
        public User[] GetAllUsers();
        public string[] GetAllUserNames();
        public string[] GetAllUserNamesExceptUser(int userId);
        public void RemoveUser(User user);
        public string[] GetUserPreferences(int userId);
        public void updatePreferences(int userId, bool PreferencesEnabled, List<string> genres);
    }
}
