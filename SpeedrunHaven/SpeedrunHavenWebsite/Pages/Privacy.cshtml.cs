using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace SpeedrunHavenWebsite.Pages
{
	public class PrivacyModel : PageModel
	{
		public string Layout { get; private set; }

		[BindProperty]
		public string UsernameFromSession { get; set; }

		private readonly ILogger<PrivacyModel> _logger;

		public PrivacyModel(ILogger<PrivacyModel> logger)
		{
			_logger = logger;
		}

		public void OnGet()
		{
			UsernameFromSession = HttpContext.Session.GetString("username");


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