using ClassLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpeedrunHavenWebsite.Pages
{
    public class LoginModel : PageModel
    {
		[BindProperty]
		public Member Member { get; set; }

		public MemberController MemberController { get; private set; }
		public void OnGet()
        {
        }

		public IActionResult OnPost()
		{
			MemberController = new();

			if (Member.Username != null && Member.Password != null)
			{
				Member member = MemberController.Get(Member.Username);
				if (member != null)
				{
					return new RedirectToPageResult("Index", member);
				}
				else
				{
					return Page();
				}
			}
			return Page();

		}
    }
}
