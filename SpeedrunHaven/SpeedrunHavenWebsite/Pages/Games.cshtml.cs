using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Components.Web;
using ClassLibrary.DAL;
using ClassLibrary.BLL;

namespace SpeedrunHavenWebsite.Pages
{
    public class GamesModel : PageModel
    {
		public string Layout { get; private set; }

		public IEnumerable<Game> GameList { get; set; }

		public int ID { get; private set; }

		public void OnGet(int id)
        {
			ViewData["Message"] = HttpContext.Session.GetString("username");

			ID = id;

			GameList = new GameDAL().ReadOnePage(ID);
		}
    }
}
