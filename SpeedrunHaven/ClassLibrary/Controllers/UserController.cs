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
			return userManager.Create(user);
		}

		public bool Update(User user)
		{
			return userManager.Update(user);
		}

		public User[] ReadAll()
		{
			return userManager.ReadAll();
		}

		public User? GetUserFromUsername(string username)
		{
			return userManager.GetUserFromUsername(username);
		}

		public User? GetUserFromId(int id)
		{
			return userManager.GetUserFromId(id);
		}

		public bool Delete(User user)
		{
			return userManager.Delete(user);
		}

		public User? LoginUsername(string username, string password)
		{
			return userManager.LoginUsername(username, password);
		}

        public User? LoginEmail(string email, string password)
        {
            return userManager.LoginEmail(email, password);
        }

		public User? LoginUsernameAdmin(string username, string password)
		{
			return userManager.LoginUsernameAdmin(username, password);
		}
    }
}
