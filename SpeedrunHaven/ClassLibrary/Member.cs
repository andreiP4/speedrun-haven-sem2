using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
	public class Member
	{
		[Required]
		public string Username { get; set; }
		[Required]
		[DataType(DataType.Password)]
		public string Password { get; set; }
		[Required]
		[DataType(DataType.EmailAddress)]
		public string Email { get; set; }
		public DateTime RegistrationDateTime { get; private set; }
		public string Country { get; set; }
		public string UsernameColour { get; set; }
		public string ProfilePicture { get; set; }
		public string Bio { get; set; }
		public Ban Ban { get; private set; }

		public Member()
		{

		}	
		
		public Member(string username, string password, string email)
		{
			Username = username;
			Password = password;
			Email = email;
			RegistrationDateTime = DateTime.Now;
		}



	}
}
