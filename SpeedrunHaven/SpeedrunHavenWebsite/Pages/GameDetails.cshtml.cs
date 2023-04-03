using ClassLibrary.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;

namespace SpeedrunHavenWebsite.Pages
{
	public class GameDetailsModel : PageModel
	{
		public string Layout { get; private set; }

		[BindProperty]
		public string UsernameFromSession { get; set; }

		public Game Game { get; set; }

		public void OnGet(int id)
        {
			UsernameFromSession = HttpContext.Session.GetString("username");

			GameDAL _gameDAL = new();
			GameController _gameController = new(_gameDAL);

			Game = _gameController.GetByID(id);

			if (UsernameFromSession != null)
			{
				Layout = "_LayoutLoggedIn";
			}
			else
			{
				Layout = "_Layout";
			}
		}
    }
}
