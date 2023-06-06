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
		private List<User> users = new List<User>();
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

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewMembers.Items.Clear();
			if (textBoxUsername.Text != string.Empty || checkBoxBanned.Checked)
			{
				textBoxUsername.Clear();
				checkBoxBanned.Checked = false;
			}
			else
			{
				foreach (User user in userController.ReadAllMembers())
				{
					LoadMember(user);
				}
			}
		}

		private void LoadMember(User user)
		{
			ListViewItem item = new ListViewItem(user.Id.ToString());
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

		private void buttonMember_Click(object sender, EventArgs e)
		{
			if (listViewMembers.SelectedItems.Count == 0)
			{
				MessageBox.Show("Please select a user!");
			}
			else
			{
				string username = listViewMembers.SelectedItems[0].SubItems[1].Text;
				User user = userController.GetUserFromUsername(username);

				MemberDetails details = new MemberDetails(user, loggedInUser);
				this.Hide();
				details.ShowDialog();
				this.Close();
			}
		}

		private void buttonBan_Click(object sender, EventArgs e)
		{
			if (listViewMembers.SelectedItems.Count == 0)
			{
				MessageBox.Show("Please select a user!");
			}
			else
			{
				string username = listViewMembers.SelectedItems[0].SubItems[1].Text;
				User user = userController.GetUserFromUsername(username);
				
				BanMemberForm form = new BanMemberForm(user, loggedInUser);
				this.Hide();
				form.ShowDialog();
				this.Close();
			}
		}

		private void Search()
		{
			listViewMembers.Items.Clear();
			string search = textBoxUsername.Text;
			bool banned = checkBoxBanned.Checked;
			
			users = userController.ReadAllMembersSearch(search).ToList();

			foreach (User user in users)
			{
				if (search != string.Empty)
				{
					if (user.Banned == banned)
					{
						LoadMember(user);
					}
				}
				else
				{
					if (banned == false)
					{
						LoadMember(user);
					}
				}
			}
			
		}

		private void textBoxUsername_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void checkBoxBanned_CheckedChanged(object sender, EventArgs e)
		{
			Search();
		}
	}
}
