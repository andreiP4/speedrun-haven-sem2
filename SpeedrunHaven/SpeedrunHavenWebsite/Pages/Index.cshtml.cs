using ClassLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics.SymbolStore;

namespace SpeedrunHavenWebsite.Pages
{
	public class IndexModel : PageModel
	{
		
		private readonly ILogger<IndexModel> _logger;

		[BindProperty]
		public Member LoggedInMember { get; set; }

		public string PageTitle { get; private set; }

		public string Layout { get; private set; }	

		public IndexModel(ILogger<IndexModel> logger)
		{
			_logger = logger;
		}

		public void OnGet(Member member)
		{
			LoggedInMember = member;

			if (LoggedInMember.Username != null && LoggedInMember.Password != null && LoggedInMember.Email != null)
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