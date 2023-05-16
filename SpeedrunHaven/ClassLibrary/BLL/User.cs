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
        public int Id { get; private set; }
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$")]
        public string Username { get; private set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public DateOnly RegistrationDate { get; private set; }
        //public string? Country { get; set; }
        public string UsernameColour { get; set; }
        public string ProfilePicture { get; set; }
        public string? Bio { get; set; }
        public bool? Banned { get; set; }
        public bool IsAdmin { get; private set; }

        public User()
        {

        }


        public User(int id, string username, string password, string email, DateOnly registrationDate, string usernameColour, string profilePicture, string bio, bool banned, bool isAdmin)
        {
            Id = id;
            Username = username;
            Password = password;
            Email = email;
            RegistrationDate = registrationDate;
            //Country = country;
            UsernameColour = usernameColour;
            ProfilePicture = profilePicture;
            Bio = bio;
            Banned = banned;
            IsAdmin = isAdmin;
        }

        public User(string username, string password, string email, bool isAdmin)
        {
            Username = username;
            Password = password;
            Email = email;
            RegistrationDate = DateOnly.FromDateTime(DateTime.Now);
            //Country = null;
            UsernameColour = "#000000";
            ProfilePicture = "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg";
            Bio = null;
            Banned = false;
            IsAdmin = isAdmin;
        }

	}
}
