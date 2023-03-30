using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.BLL;

namespace SpeedrunHavenDesktop
{
	public partial class LoginForm : Form
	{
		AdminDAL _adminDAL = new AdminDAL();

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

			Admin admin = _adminDAL.Read(username);

			if (admin != null)
			{
				if (admin.Password == password)
				{
					LandingForm landingForm = new LandingForm(admin);
					this.Hide();
					landingForm.ShowDialog();
					this.Close();
				}
				else
				{
					MessageBox.Show("Incorrect password!");
				}
			}
			else
			{
				MessageBox.Show("This user does not exist!");
			}
		}
	}
}