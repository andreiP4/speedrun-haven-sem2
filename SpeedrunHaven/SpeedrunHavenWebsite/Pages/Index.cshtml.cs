using ClassLibrary.BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics.SymbolStore;
using Microsoft.AspNetCore.Http;

namespace SpeedrunHavenWebsite.Pages
{
	public class IndexModel : PageModel
	{
		
		private readonly ILogger<IndexModel> _logger;


		public string PageTitle { get; private set; }

		public string Layout { get; private set; }

		[BindProperty]
		public string UsernameFromSession { get; set; }

		public IndexModel(ILogger<IndexModel> logger)
		{
			_logger = logger;
		}

		public void OnGet(Member member)
		{
			UsernameFromSession = HttpContext.Session.GetString("username");


			if (UsernameFromSession != null)
			{
				PageTitle = "Speedrun Haven - Logged in";
				Layout = "_LayoutLoggedIn";
			}
			else
			{
				PageTitle = "Speedrun Haven - Logged out";
				Layout = "_Layout";
			}
		}
	}
}