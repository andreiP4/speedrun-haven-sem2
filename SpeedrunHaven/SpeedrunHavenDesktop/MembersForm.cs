using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;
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
	public partial class MembersForm : Form
	{
		private User loggedInUser;
		private UserController userController = new(new UserDAL());
		public MembersForm(User admin)
		{
			InitializeComponent();
			loggedInUser = admin;
			
			foreach (User user in userController.ReadAllMembers())
			{
				LoadMember(user);
			}
		}

		private void MembersForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void buttonLogout_Click(object sender, EventArgs e)
		{
			LoginForm loginForm = new LoginForm();
			this.Hide();
			loginForm.ShowDialog();
			this.Close();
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

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(loggedInUser);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void buttonBans_Click(object sender, EventArgs e)
		{
			BansForm bansForm = new BansForm(loggedInUser);
			this.Hide();
			bansForm.ShowDialog();
			this.Close();
		}

		private void buttonApplyFilters_Click(object sender, EventArgs e)
		{
			listViewMembers.Items.Clear();
			foreach (User user in userController.ReadAllMembers())
			{
				if (user.Username.Contains(textBoxUsername.Text))
				{
					if (user.Email.Contains(textBoxEmail.Text))
					{
						if (user.Banned == checkBoxBanned.Checked)
							LoadMember(user);
					}
				}
			}
		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewMembers.Items.Clear();
			textBoxUsername.Clear();
			textBoxEmail.Clear();
			checkBoxBanned.Checked = false;
			foreach (User user in userController.ReadAllMembers())
			{
				LoadMember(user);
			}
		}

		private void LoadMember(User user)
		{
			ListViewItem item = new ListViewItem("");
			item.SubItems.Add(user.Username);
			item.SubItems.Add(user.Email);
			item.SubItems.Add(user.RegistrationDate.ToString());
			if (user.Banned == true)
			{
				item.SubItems.Add("Banned");
			}
			else
			{
				item.SubItems.Add("Not banned");
			}
			listViewMembers.Items.Add(item);
		}
	}
}
