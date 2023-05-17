using ClassLibrary.DAL;
using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Interfaces;

namespace ClassLibrary.Controllers
{
	public class UserController
	{
		private IUserManagement userManager;
		public UserController(IUserManagement _userManager)
		{
			userManager = _userManager;
		}

		public bool Create(User user)
		{
			if (user != null)
			{
				foreach (User user1 in ReadAll())
				{
					if (user1.Username == user.Username)
					{
						return false;
					}
				}
				return userManager.Create(user);
			}
			return false;
		}

		public bool Update(User user)
		{
			if (user != null && GetUserFromId(user.Id) != null)
				return userManager.Update(user);
			return false;
		}

		public User[] ReadAll()
		{
			return userManager.ReadAll();
        }
        public User[] ReadAllBanned()
		{
			return userManager.ReadAllBanned();
		}
        public User[] ReadAllMembers()
		{
			return userManager.ReadAllMembers();
		}
        public User[] ReadAllAdmins()
		{
			return userManager.ReadAllAdmins();
		}

        public User? GetUserFromUsername(string username)
		{
			if (username.Length > 0)
				return userManager.GetUserFromUsername(username);
			return null;
		}

		public User? GetUserFromId(int id)
		{
			if (id > 0)
				return userManager.GetUserFromId(id);
			return null;
		}

		public bool Delete(User user)
		{
			if (user != null && GetUserFromId(user.Id) != null)
				return userManager.Delete(user);
			return false;
		}

		public User? LoginUsername(string username, string password)
		{
			if (username.Length > 0 && password.Length > 0)
				return userManager.LoginUsername(username, password);
			return null;
		}

        public User? LoginEmail(string email, string password)
        {
            if (email.Length > 0 && password.Length > 0)
				return userManager.LoginEmail(email, password);
			return null;
        }

		public User? LoginUsernameAdmin(string username, string password)
		{
			if (username.Length > 0 && password.Length > 0)
				return userManager.LoginUsernameAdmin(username, password);
			return null;
		}
    }
}
