using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;

namespace SpeedrunHavenWebsite.Pages
{
    public class MyAccountModel : PageModel
    {
        public UserController UserController { get; set; }
        [BindProperty]
        public Member Member { get; set; }

        public MemberDAL memberDAL = new();

        public void OnGet()
        { 
            string username = HttpContext.Session.GetString("username");
            ViewData["Message"] = username;
            UserController userController = new(memberDAL);

            Member = userController.GetMemberFromUsername(username);

        }

        //public IActionResult OnPost()
        //{

        //}
    }
}
