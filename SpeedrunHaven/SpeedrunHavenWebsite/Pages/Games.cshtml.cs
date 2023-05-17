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
		public string Layout { get; private set; }

		public Game[] GameList { get; set; }

        public Game[] AllGameList { get; set; }

		private GameController gameController = new(new GameDAL());

        public int ID { get; private set; }

		public void OnGet(int id)
        {
			ViewData["Message"] = HttpContext.Session.GetString("username");

			ID = id;

			AllGameList = gameController.ReadAll();

			GameList = gameController.ReadOnePage(ID);
		}
    }
}
