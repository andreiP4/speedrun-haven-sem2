using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpeedrunHavenDesktop
{
	internal abstract class User
	{
		private string Email { get; set; }
		public string Username { get; private set; }
		private string Password { get; set; }

		public void ChangeEmail(string email)
		{
			Email = email;
		}

		public void ChangeUsername(string username)
		{
			Username = username;
		}

		public void ChangePassword(string password)
		{
			Password = password;
		}
	}
}
