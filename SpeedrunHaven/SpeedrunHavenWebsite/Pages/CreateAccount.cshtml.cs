using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary;

namespace SpeedrunHavenWebsite.Pages
{
    public class CreateAccountModel : PageModel
    {
        [BindProperty]
        public Member Member { get; set; }

        public Member LoggedInMember { get; private set; }

        public MemberController _memberController = new();

        
        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            Member member = new Member(Member.Email, Member.Username, Member.Password);
            _memberController.Add(member);
            _memberController.LogInMember(member);
            
            return new RedirectToPageResult("Index", _memberController);
        }
    }
}
