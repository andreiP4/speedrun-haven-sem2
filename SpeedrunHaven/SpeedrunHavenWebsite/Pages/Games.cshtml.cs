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

		[BindProperty]
		public string UsernameFromSession { get; set; }

		public IEnumerable<Game> GameList { get; set; }

		public void OnGet()
        {
			UsernameFromSession = HttpContext.Session.GetString("username");

			GameList = new GameDAL().ReadAll();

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
