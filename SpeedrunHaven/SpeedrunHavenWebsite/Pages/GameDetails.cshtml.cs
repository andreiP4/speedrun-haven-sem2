using ClassLibrary.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.BLL;
using ClassLibrary.DAL;
using ClassLibrary.Controllers;

namespace SpeedrunHavenWebsite.Pages
{
	public class GameDetailsModel : PageModel
	{
		public string Layout { get; private set; }

		public Game Game { get; set; }

        private GameController gameController = new(new GameDAL());

        public void OnGet(int id)
        {
			ViewData["Message"] = HttpContext.Session.GetString("username");

			Game = gameController.ReadByID(id);
		}
    }
}
