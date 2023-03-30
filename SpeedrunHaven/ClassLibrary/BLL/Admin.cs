using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class Admin : User
	{
		public string Username { get; private set; }
		public string Password { get; private set; }
		public string Email { get; private set; }

		public Admin(string username, string password, string email) : base(username, password, email)
		{
			Username = base.Username;
			Password = base.Password;
			Email = base.Email;
		}
	}
}
