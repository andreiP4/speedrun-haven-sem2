using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using User = ClassLibrary.BLL.User;

namespace SpeedrunHavenDesktop
{
	public partial class BansForm : Form
	{
		private User loggedInUser;
		private BanController banController = new(new BanDAL());
		private UserController userManager = new(new UserDAL());
		List<Ban> bans = new List<Ban>();
		public BansForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;

			radioButtonDate.Checked = true;

			foreach (Ban ban in banController.ReadAll())
			{
				LoadBan(ban);
			}
		}

		private void BansForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void buttonMembers_Click(object sender, EventArgs e)
		{
			MembersForm membersForm = new MembersForm(loggedInUser);
			this.Hide();
			membersForm.ShowDialog();
			this.Close();
		}

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(loggedInUser);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void buttonUnban_Click(object sender, EventArgs e)
		{
			if (listViewBans.SelectedItems.Count == 0) 
			{
				MessageBox.Show("Please select a ban!");
			}
			else
			{
				string username = listViewBans.SelectedItems[0].SubItems[1].Text;
				User user = userManager.GetUserFromUsername(username);
				user.Banned = false;
				if (userManager.Update(user))
				{
					MessageBox.Show("User unbanned!");
					listViewBans.Items.Clear();
					foreach (Ban ban in banController.ReadAll())
					{
						LoadBan(ban);
					}
				}
			}
		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewBans.Items.Clear();
			textBoxUsername.Clear();
			dateTimePickerDate.Value = DateTime.Today;
			radioButtonDate.Checked = true;
			radioButtonStartDate.Checked = false;
			radioButtonEndDate.Checked = false;
			foreach (Ban ban in banController.ReadAll())
			{
				LoadBan(ban);
			}
		}

		private void Search()
		{
			string search = textBoxUsername.Text;
			DateOnly date = DateOnly.FromDateTime(dateTimePickerDate.Value);
			bool startDate = false;
			bool noDate = false;
			if (radioButtonDate.Checked)
			{
				noDate = true;
			}
			if (radioButtonStartDate.Checked)
			{
				noDate = false;
				startDate = true;
			}
			else if (radioButtonEndDate.Checked)
			{
				noDate = false;
				startDate = false;
			}

			listViewBans.Items.Clear();

			foreach (Ban ban in banController.ReadAllSearch(search))
			{
				if (noDate)
				{
					bans.Add(ban);
				}
				else
				{
					if (startDate)
					{
						if (ban.StartDate == date)
						{
							bans.Add(ban);
						}
					}
					else
					{
						if (ban.EndDate == date)
						{
							bans.Add(ban);
						}
					}
				}

			}
			foreach (Ban ban in bans)
			{
				LoadBan(ban);
			}
			
		}

		private void LoadBan(Ban ban)
		{
			ListViewItem item = new ListViewItem(ban.Id.ToString());
			item.SubItems.Add(ban.Member.Username);
			item.SubItems.Add(ban.StartDate.ToShortDateString());
			item.SubItems.Add(ban.EndDate.ToShortDateString());
			item.SubItems.Add(ban.Reason);
			listViewBans.Items.Add(item);
		}

		private void textBoxUsername_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void dateTimePickerDate_ValueChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void buttonBan_Click(object sender, EventArgs e)
		{
			BanMemberForm form = new(new User(), loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}
	}
}
