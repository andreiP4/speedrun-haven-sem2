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
		public Admin(string username, string password, string email) : base(username, password, email)
		{
			this.Username = base.Username;
			this.Password = base.Password;
			this.Email = base.Email;
		}
	}
}
