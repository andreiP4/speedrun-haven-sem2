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

        public MemberController MemberController { get; private set; }
        
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            MemberController = new();
            
            Member member = new Member(Member.Email, Member.Username, Member.Password);
            if (member.Username != null && member.Password != null && member.Email != null) 
            {
                MemberController.Add(member);
                LoggedInMember = member;
                return new RedirectToPageResult("Index", LoggedInMember);
            }
            return Page();
        }
    }
}
