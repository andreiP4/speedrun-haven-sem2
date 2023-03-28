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
		[MinLength(3, ErrorMessage = "Please supply a username or an email with at least 3 characters")]
		public string LoginInfo { get; set; }

		[BindProperty]
		[Required]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		private MemberDAL MemberDAL = new MemberDAL();

		public void OnGet()
        {
        }

		public IActionResult OnPost()
		{
			Member member = new Member();
			Member loggedInMember = new Member();
			if (LoginInfo.Contains("@"))
			{
				member.LoginEmail(LoginInfo, Password);
				loggedInMember = MemberDAL.LoginEmail(LoginInfo, Password);
				if (loggedInMember != null)
				{
					if (member.Email == loggedInMember.Email)
					{
						HttpContext.Session.SetString("username", loggedInMember.Username);
						return RedirectToPage("Index");
					}
				}
				return Page();
			}
			else
			{
				member.LoginUsername(LoginInfo, Password);
				loggedInMember = MemberDAL.LoginUsername(LoginInfo, Password);
				if (loggedInMember != null)
				{
					if (member.Username == loggedInMember.Username)
					{
						HttpContext.Session.SetString("username", loggedInMember.Username);
						return RedirectToPage("Index");
					}
				}
				return Page();
			}
		}
    }
}
