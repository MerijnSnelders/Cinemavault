using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IUserManager
    {
        public void AddUser(User user);
        public void UpdateUser(int id, string email);
        public User GetUser(int id);
        public User GetSessionUser();
        public bool IsLoggedIn();
        public User? Login(string username, string password);
        public User[] GetAllUsers();
        public string[] GetAllUserNames();
    }
}
