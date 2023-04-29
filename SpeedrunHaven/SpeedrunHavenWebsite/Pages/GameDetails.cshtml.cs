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

		public Game Game { get; set; }

		public void OnGet(int id)
        {
			ViewData["Message"] = HttpContext.Session.GetString("username");

			GameDAL _gameDAL = new();
			GameController _gameController = new(_gameDAL);

			Game = _gameController.GetByID(id);
		}
    }
}
