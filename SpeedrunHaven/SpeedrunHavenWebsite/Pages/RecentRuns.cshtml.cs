using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace SpeedrunHavenWebsite.Pages
{
    public class RecentRunsModel : PageModel
    {
		public string Layout { get; private set; }

		public void OnGet()
		{
			ViewData["Message"] = HttpContext.Session.GetString("username");
		}
	}
}
