using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class User
	{
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$")]
        public string Username { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public RoleType Role { get; private set; }
        public DateOnly RegistrationDate { get; private set; }
        public string? Country { get; set; }
        public string UsernameColour { get; set; }
        public string ProfilePicture { get; set; }
        public string? Bio { get; set; }
        public bool Banned { get; set; }

        public User()
        {

        }

        public User(string username, string password, string email)
        {
            Username = username;
            Password = password;
            Email = email;
            Role = RoleType.Member;
            RegistrationDate = DateOnly.FromDateTime(DateTime.Now);
            Country = null;
            UsernameColour = "#000000";
            ProfilePicture = "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg";
            Bio = null;
            Banned = false;
        }

        public User(string username, string password, string email, RoleType role, DateOnly registrationDate, string country, string usernameColour, string profilePicture, string bio, bool banned)
        {
            Username = username;
            Password = password;
            Email = email;
            Role = role;
            RegistrationDate = registrationDate;
            Country = country;
            UsernameColour = usernameColour;
            ProfilePicture = profilePicture;
            Bio = bio;
            Banned = banned;
        }

        public void LoginEmail(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public void LoginUsername(string username, string password)
        {
            Username = username;
            Password = password;
        }
        
	}
}
