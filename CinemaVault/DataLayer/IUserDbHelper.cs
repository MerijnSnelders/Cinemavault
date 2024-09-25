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
        public void UpdateUser(int id, string email);
        public User GetUser(int id);
        public User[] GetAllUsers();
        public string[] GetAllUserNames();
        public void RemoveUser(User user);
    }
}
