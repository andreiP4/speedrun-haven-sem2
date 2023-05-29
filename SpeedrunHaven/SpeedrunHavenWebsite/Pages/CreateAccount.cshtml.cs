using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.BLL;
using ClassLibrary.DAL;
using Microsoft.AspNetCore.Http;
using ClassLibrary.Controllers;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SpeedrunHavenWebsite.Pages
{
    [AllowAnonymous]
    public class CreateAccountModel : PageModel
    {
        [BindProperty]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please supply an email with at least 3 characters!")]
        [Required]
        [RegularExpression(@"^[\w\.]+@([\w]+\.)+[\w]{2,4}$")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [BindProperty]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Please supply a username with at least 3 characters!")]
        [Required]
		public string Username { get; set; }

        [BindProperty]
        [MinLength(4, ErrorMessage = "Please supply a password with at least 4 characters!")]
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        private UserController userController = new(new UserDAL());
        
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            
            if (ModelState.IsValid) 
            {
                User user = new User(Username, Password, Email, false);
                userController.Create(user);
                var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, "LoggedIn"),
                    };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                return RedirectToPage("Index");
            }
            else
                return Page();
        }
    }
}
