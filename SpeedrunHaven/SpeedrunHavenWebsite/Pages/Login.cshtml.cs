using ClassLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpeedrunHavenWebsite.Pages
{
    public class LoginModel : PageModel
    {
		[BindProperty]
		public Member Member { get; set; }

		public MemberController _memberController = new();
		public void OnGet()
        {

        }

		public IActionResult OnPost()
		{
			Member member = _memberController.Get(Member.Username);

			return new RedirectToPageResult("Index", member);
		}
    }
}
