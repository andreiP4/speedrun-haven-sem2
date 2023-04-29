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

		public IndexModel(ILogger<IndexModel> logger)
		{
			_logger = logger;
		}

		public void OnGet()
		{

			ViewData["Message"] = HttpContext.Session.GetString("username");


			if (ViewData["Message"] != null)
			{
				PageTitle = "Speedrun Haven - Logged in";
			}
			else
			{
				PageTitle = "Speedrun Haven - Logged out";
			}
		}
	}
}