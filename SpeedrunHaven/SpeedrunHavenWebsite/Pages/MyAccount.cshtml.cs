using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;
using System.Net.NetworkInformation;
using System.ComponentModel.DataAnnotations;

namespace SpeedrunHavenWebsite.Pages
{
    public class MyAccountModel : PageModel
    {
        [BindProperty]
        public User User{ get; set; }

        [BindProperty]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        private UserController userController = new(new UserDAL());

        //[BindProperty]
        //public string Country { get; set; }

        [BindProperty]
        public string Bio { get; set; }

        public void OnGet()
        { 
            string username = HttpContext.Session.GetString("username");
            ViewData["Message"] = username;

            User = userController.GetUserFromUsername(username);

            //if (User.Country == null || User.Country == "")
            //{
            //    Country = "Select a country...";
            //}
            //else Country = User.Country;

        }

        public IActionResult OnPost()
        {
			string username = HttpContext.Session.GetString("username");
			ViewData["Message"] = username;
			User = userController.GetUserFromUsername(username);

            User.Email = Email;
            User.Bio = Bio;

            //User.UsernameColour = UsernameColour;
            //User.Country = Country;
            
			userController.Update(User);
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            string username = HttpContext.Session.GetString("username");
            ViewData["Message"] = username;
            User = userController.GetUserFromUsername(username);

            userController.Delete(User);
            HttpContext.Session.Clear();
            return new RedirectToPageResult("Index");
        }
    }
}
