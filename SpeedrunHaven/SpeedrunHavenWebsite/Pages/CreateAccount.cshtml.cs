using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.BLL;
using Microsoft.AspNetCore.Http;
using ClassLibrary.Controllers;
using System.ComponentModel.DataAnnotations;
using ClassLibrary.DAL;

namespace SpeedrunHavenWebsite.Pages
{
    public class CreateAccountModel : PageModel
    {
        [BindProperty]
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [BindProperty]
		[Required]
        [MinLength(3, ErrorMessage = "Please supply a username with at least 3 characters")]
		public string Username { get; set; }

        [BindProperty]
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        UserDAL userDAL = new();
        
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            
            if (ModelState.IsValid) 
            {
                User user = new User(Username, Password, Email);
                userDAL.Create(user);
				HttpContext.Session.SetString("username", Username);
				return RedirectToPage("Index");
            }
            else
                return Page();
        }
    }
}
