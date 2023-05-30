using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Components.Web;
using ClassLibrary.DAL;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;

namespace SpeedrunHavenWebsite.Pages
{
    public class GamesModel : PageModel
    {
        public Game[] GameList { get; set; }

        public Game[] AllGameList { get; set; }

        private GameController gameController = new(new GameDAL());

        public int ID { get; private set; } = 0;

        public int Count { get; private set; }

        public int pageSize = 4;

		[BindProperty]
        public string SearchQuery { get; set; }

		public int TotalPages { get; set; }

		public IActionResult OnGet(int id)
        {
			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;

			ID = id;

			AllGameList = gameController.ReadAll();

            Count = AllGameList.Count();

			GameList = AllGameList.Skip(ID * pageSize).Take(pageSize).ToArray();

			TotalPages = (int)Math.Ceiling(decimal.Divide(Count, pageSize));

			if (ID >= TotalPages)
            {
				return RedirectToPage("/Games");
			}
			else
			{
				return Page();
			}

		}

		public IActionResult OnPost(int id)
        {
			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;

			ID = id;

			AllGameList = gameController.ReadAllByName(SearchQuery);

			Count = AllGameList.Count();

			GameList = AllGameList.Skip(ID * pageSize).Take(pageSize).ToArray();

			TotalPages = (int)Math.Ceiling(decimal.Divide(Count, pageSize));

			if (ID >= TotalPages)
			{
				return RedirectToPage("/Games");
			}
			else
			{
				return Page();
			}
		}

		public IActionResult OnPostClear()
		{
			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;

			return RedirectToPage("/Games");
		}
    }
}
