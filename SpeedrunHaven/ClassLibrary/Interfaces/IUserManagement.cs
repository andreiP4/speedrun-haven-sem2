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
        public User[] ReadAllMembersSearch(string search);
        public bool Update(User user);
        public bool Delete(User user);
        public string? GetSalt(User user);
        public User? GetUserFromUsername(string username);
        public User? GetUserFromId(int id);
    }
}
