using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface IUserManagement
    {
        public bool Create(User user);
        public User[] ReadAll();
        public User[] ReadAllBanned();
        public User[] ReadAllMembers();
        public User[] ReadAllAdmins();
        public bool Update(User user);
        public bool Delete(User user);
        public User? LoginUsername(string username, string password);
        public User? LoginEmail(string email, string password);
        public User? GetUserFromUsername(string username);
        public User? GetUserFromId(int id);
        public User? LoginUsernameAdmin(string username, string pasword);
    }
}
