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

		public void OnGet()
        {
			ViewData["Message"] = HttpContext.Session.GetString("username");

			GameList = new GameDAL().ReadAll();
		}
    }
}
