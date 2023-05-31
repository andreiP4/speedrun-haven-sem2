using ClassLibrary.Controllers;
using ClassLibrary.BLL;
using ClassLibrary.DAL;

namespace SpeedrunHavenDesktop
{
	public partial class LoginForm : Form
	{
		private LoginController loginController = new();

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

			User loggedInUser = loginController.LoginUsernameAdmin(username, password);


			if (loggedInUser != null)
			{
				LandingForm landingForm = new LandingForm(loggedInUser);
				this.Hide();
				landingForm.ShowDialog();
				this.Close();
			}
			else
			{
				MessageBox.Show("Incorrect login details.");
				textBoxUsername.Text = string.Empty;
				textBoxPassword.Text = string.Empty;
			}
		}
	}
}