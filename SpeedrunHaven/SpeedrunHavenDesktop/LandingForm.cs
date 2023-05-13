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
	public partial class LandingForm : Form
	{
		private User loggedInUser; 
		public LandingForm(User admin)
		{
			InitializeComponent();
			loggedInUser = admin;
			labelWelcome.Text = $"Welcome, {loggedInUser.Username}!";
		}

		private void LandingForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void buttonSubmissions_Click(object sender, EventArgs e)
		{
			SubmissionsForm submissionsForm = new SubmissionsForm(loggedInUser);
			this.Hide();
			submissionsForm.ShowDialog();
			this.Close();
		}

		private void buttonGames_Click(object sender, EventArgs e)
		{
			GamesForm gamesForm = new GamesForm(loggedInUser);
			this.Hide();
			gamesForm.ShowDialog();
			this.Close();
		}

		private void buttonMembers_Click(object sender, EventArgs e)
		{
			MembersForm membersForm = new MembersForm(loggedInUser);
			this.Hide();
			membersForm.ShowDialog();
			this.Close();
		}

		private void buttonBans_Click(object sender, EventArgs e)
		{
			BansForm bansForm = new BansForm(loggedInUser);
			this.Hide();
			bansForm.ShowDialog();
			this.Close();
		}

		private void buttonLogout_Click(object sender, EventArgs e)
		{
			LoginForm loginForm = new LoginForm();
			this.Hide();
			loginForm.ShowDialog();
			this.Close();
		}

		private void buttonPendingSubmissions_Click(object sender, EventArgs e)
		{
			PendingSubmissionsForm pendingSubmissionsForm = new PendingSubmissionsForm(loggedInUser);
			this.Hide();
			pendingSubmissionsForm.ShowDialog();
			this.Close();
		}
	}
}
