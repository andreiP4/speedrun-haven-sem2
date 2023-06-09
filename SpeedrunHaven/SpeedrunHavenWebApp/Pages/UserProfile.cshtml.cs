using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpeedrunHavenWebsite.Pages
{
    public class UserProfileModel : PageModel
    {
        [BindProperty]
        public User User { get; set; }

        private UserController userController = new(new UserDAL());

        private SubmissionController submissionController = new(new SubmissionDAL());
        [BindProperty]
        public Submission[] submissions { get; set; }

        public void OnGet(int id)
        {
            string username = HttpContext.User.Identity.Name;
            ViewData["Message"] = username;

            User = userController.GetUserFromId(id);

            submissions = submissionController.ReadRecent(User.Id);
        }
    }
}
