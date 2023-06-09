using ClassLibrary.BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics.SymbolStore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;

namespace SpeedrunHavenWebsite.Pages
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private UserController userController = new(new UserDAL());
        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public User LoggedUser { get; private set; }

        private SubmissionController submissionController = new(new SubmissionDAL());
        [BindProperty]
        public Submission[] submissions { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            string username = HttpContext.User.Identity.Name;

            ViewData["Message"] = username;

            LoggedUser = userController.GetUserFromUsername(username);

            submissions = submissionController.ReadRecent("");
        }
    }
}