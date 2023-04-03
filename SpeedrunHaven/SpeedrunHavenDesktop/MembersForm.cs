using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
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
		private Admin _admin;
		private MemberDAL _memberDAL;
		private UserController _memberController;
		public MembersForm(Admin admin)
		{
			InitializeComponent();
			_admin = admin;
			_memberDAL = new();
			_memberController = new(_memberDAL);
			
			foreach (Member member in _memberController.GetAllMembers())
			{
				LoadMember(member);
			}
		}

		private void MembersForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void buttonSubmissions_Click(object sender, EventArgs e)
		{
			SubmissionsForm submissionsForm = new SubmissionsForm(_admin);
			this.Hide();
			submissionsForm.ShowDialog();
			this.Close();
		}

		private void buttonGames_Click(object sender, EventArgs e)
		{
			GamesForm gamesForm = new GamesForm(_admin);
			this.Hide();
			gamesForm.ShowDialog();
			this.Close();
		}

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(_admin);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void buttonBans_Click(object sender, EventArgs e)
		{
			BansForm bansForm = new BansForm(_admin);
			this.Hide();
			bansForm.ShowDialog();
			this.Close();
		}

		private void buttonApplyFilters_Click(object sender, EventArgs e)
		{
			listViewMembers.Items.Clear();
			foreach (Member member in _memberController.GetAllMembers())
			{
				if (member.Username.Contains(textBoxUsername.Text))
				{
					if (member.Email.Contains(textBoxEmail.Text))
					{
						if (member.Banned == checkBoxBanned.Checked)
							LoadMember(member);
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
			foreach (Member member in _memberController.GetAllMembers())
			{
				LoadMember(member);
			}
		}

		private void LoadMember(Member member)
		{
			ListViewItem item = new ListViewItem("");
			item.SubItems.Add(member.Username);
			item.SubItems.Add(member.Email);
			item.SubItems.Add(member.RegistrationDate.ToString());
			if (member.Banned)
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
