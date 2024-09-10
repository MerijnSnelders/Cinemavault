using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class UserDbHelper : IUserDbHelper
    {
        public UserDbHelper() { }
        public void AddUser(User user)
        {

        }
        public void UpdateUser(int id, string email)
        {

        }
        public User GetUser(int id)
        {
            return null;
        }
        public User[] GetAllUsers()
        {
            return null;
        }
    }
}
