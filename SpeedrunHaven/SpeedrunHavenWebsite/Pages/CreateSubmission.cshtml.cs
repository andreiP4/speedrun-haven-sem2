using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpeedrunHavenWebsite.Pages
{
    public class CreateSubmissionModel : PageModel
    {
        [BindProperty]
        public int Id { get; set; }
		[BindProperty]
		public int Type { get; set; }
		[BindProperty]
        public User User { get; set; }
        [BindProperty]
        public Game Game { get; set; }
        [BindProperty]
        public DateOnly Date { get; set; }
		[BindProperty]
		public int Hours { get; set; }
        [BindProperty]
        public int Minutes { get; set; }
		[BindProperty]
		public int Seconds { get; set; }
		[BindProperty]
        public int Platform { get; set; }
        [BindProperty]
        public string Link { get; set; }
        [BindProperty]
        public bool TAS { get; set; }
		[BindProperty]
		public bool Glitchless { get; set; }
		[BindProperty]
		public bool AnyPercent { get; set; }

		private GameController gameController = new(new GameDAL());
        private UserController userController = new(new UserDAL());
        private SubmissionController submissionController = new(new SubmissionDAL());

        public IActionResult OnGet(int id, int type)
        {
            Id = id;
            Type = type;

			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;

            User = userController.GetUserFromUsername(username);

            if (User.Banned == true)
            {
                TempData["Message"] = "You are not allowed to create submissions when you are banned!";
                return RedirectToPage("./GameDetails", new { id = Id });
            }

			Game = gameController.ReadByID(Id);

            return Page();
		}
        public IActionResult OnPost(int id, int type)
        {
			Id = id;
			Type = type;

			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;

            User = userController.GetUserFromUsername(username);

			Game = gameController.ReadByID(Id);

            if (Date > DateOnly.FromDateTime(DateTime.Now))
            {
                TempData["Message"] = "You cannot create a submission in the future!";
                return Page();
            }

            if (Type == 1)
            {
                TimeSpan time = new TimeSpan(Hours, Minutes, Seconds);
                EnumPlatform platform = (EnumPlatform)Platform;
                RankedSubmission submission = new(User, Game, Date, time, platform, Link);
                submissionController.Create(submission);
                return RedirectToPage("./GameDetails", new { id = Id });

			}
            else
            {
				TimeSpan time = new TimeSpan(Hours, Minutes, Seconds);
				EnumPlatform platform = (EnumPlatform)Platform;
                UnrankedSubmission submission = new(User, Game, Date, time, platform, TAS, Glitchless, AnyPercent);
				submissionController.Create(submission);

                if(time < Game.BestTime)
                {
                    Game.BestTime = time;
                }
                Game.TotalTime = Game.TotalTime.Add(time);
                Game.NumberOfRuns++;
                if (!gameController.UserPlayedBefore(User, Game))
                {
                    Game.NumberOfPlayers++;
                }
                gameController.Update(Game);

				return RedirectToPage("./GameDetails", new { id = Id });
			}
		}
    }
}
