using ClassLibrary.Controllers;
using ClassLibrary.BLL;

namespace SpeedrunHavenDesktop
{
	public partial class LoginForm : Form
	{
		private UserController userController = new();

		public LoginForm()
		{
			InitializeComponent();
		}

		private void buttonLogin_Click(object sender, EventArgs e)
		{
			string username = textBoxUsername.Text;
			string password = textBoxPassword.Text;

			if (username == string.Empty || password == string.Empty)
			{
				MessageBox.Show("Please fill in all the fields!");
				return;
			}

			User loggedInUser = userController.LoginUsername(username, password);


			if (loggedInUser != null)
			{
				if (loggedInUser.IsAdmin)
				{
					LandingForm landingForm = new LandingForm(loggedInUser);
					this.Hide();
					landingForm.ShowDialog();
					this.Close();
				}
				else
				{
					MessageBox.Show("You do not have access to this application.");
				}
			}
			else
			{
				MessageBox.Show("Incorrect login details");
			}
		}
	}
}