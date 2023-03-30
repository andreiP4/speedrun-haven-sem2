using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpeedrunHavenDesktop
{
	public partial class BansForm : Form
	{
		private Admin _admin;
		public BansForm(Admin admin)
		{
			InitializeComponent();
			_admin = admin;
		}

		private void BansForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void buttonLogout_Click(object sender, EventArgs e)
		{
			_admin = null;
			LoginForm loginForm = new LoginForm();
			this.Hide();
			loginForm.ShowDialog();
			this.Close();
		}

		private void buttonPendingSubmissions_Click(object sender, EventArgs e)
		{
			PendingSubmissionsForm pendingSubmissionsForm = new PendingSubmissionsForm(_admin);
			this.Hide();
			pendingSubmissionsForm.ShowDialog();
			this.Close();
		}

		private void buttonGames_Click(object sender, EventArgs e)
		{
			GamesForm gamesForm = new GamesForm(_admin);
			this.Hide();
			gamesForm.ShowDialog();
			this.Close();
		}

		private void buttonMembers_Click(object sender, EventArgs e)
		{
			MembersForm membersForm = new MembersForm(_admin);
			this.Hide();
			membersForm.ShowDialog();
			this.Close();
		}

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(_admin);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}
	}
}
