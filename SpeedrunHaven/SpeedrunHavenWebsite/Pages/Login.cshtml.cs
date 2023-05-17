using ClassLibrary.BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using System.ComponentModel.DataAnnotations;

namespace SpeedrunHavenWebsite.Pages
{
    public class LoginModel : PageModel
    {
		[BindProperty]
		[Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please supply a username or an email with at least 3 characters!")]
        public string LoginInfo { get; set; }

		[BindProperty]
		[Required]
		[MinLength(4)]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		private UserController userController = new(new UserDAL());

		public void OnGet()
        {
        }

		public IActionResult OnPost()
		{
			User loggedInUser = new User();
			if (LoginInfo.Contains("@"))
			{
				loggedInUser = userController.LoginEmail(LoginInfo, Password);
                if (loggedInUser!= null)
				{
					HttpContext.Session.SetString("username", loggedInUser.Username);
					return RedirectToPage("Index");
				}
				return Page();
			}
			else
			{
				loggedInUser = userController.LoginUsername(LoginInfo, Password);
                if (loggedInUser != null)
				{
					HttpContext.Session.SetString("username", loggedInUser.Username);
					return RedirectToPage("Index");
					
				}
				return Page();
			}
		}
    }
}
