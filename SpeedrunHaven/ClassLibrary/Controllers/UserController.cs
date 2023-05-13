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
		private IUserManagement userManager = new UserDAL();
		public UserController()
		{
		}

		public void Create(User user)
		{
			userManager.Create(user);
		}

		public void Delete(User user) 
		{
			userManager.Delete(user);
		}

		public User[] ReadAll()
		{
			return userManager.ReadAll();
		}

		public User GetUserFromUsername(string username)
		{
			foreach (User user in ReadAll())
			{
				if (user.Username == username) return user;
			}
			return null;
		}

		public User LoginUsername(string username, string password)
		{
			return userManager.LoginUsername(username, password);
		}

        public User LoginEmail(string email, string password)
        {
            return userManager.LoginEmail(email, password);
        }
    }
}
