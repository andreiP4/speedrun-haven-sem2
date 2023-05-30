using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace SpeedrunHavenWebsite.Pages
{
    public class RecentRunsModel : PageModel
    {
		public void OnGet()
		{
			string username = HttpContext.User.Identity.Name;

			ViewData["Message"] = username;
		}
	}
}
