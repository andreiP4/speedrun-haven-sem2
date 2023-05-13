using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;

namespace SpeedrunHavenWebsite.Pages
{
    public class MyAccountModel : PageModel
    {
        [BindProperty]
        public User User{ get; set; }

        private UserController userController = new();

        public void OnGet()
        { 
            string username = HttpContext.Session.GetString("username");
            ViewData["Message"] = username;

            User = userController.GetUserFromUsername(username);

        }

        //public IActionResult OnPost()
        //{

        //}
    }
}
