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
	public partial class BanMemberForm : Form
	{
		private UserController userController = new(new UserDAL());
		private BanController banController = new(new BanDAL());
		private User loggedInUser;
		private User member;
		public BanMemberForm(User user, User admin)
		{
			InitializeComponent();

			loggedInUser = admin;
			member = user;

			foreach (User u in userController.ReadAllMembers())
			{
				if (u.Banned == false)
				{
					comboBoxMember.Items.Add(u.Username);
				}
			}

			if (member.Username == null)
			{
				labelChoice.Text = "Select a member:";
				comboBoxMember.SelectedIndex = -1;
			}
			else
			{
				labelChoice.Text = "Member selected:";
				comboBoxMember.Enabled = false;
				comboBoxMember.SelectedItem = member.Username;
			}
			dateTimePickerStartDate.Value = DateTime.Today;
			dateTimePickerEndDate.Value = DateTime.Today;
			textBoxReason.Text = string.Empty;

		}

		private void BanMemberForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void buttonBack_Click(object sender, EventArgs e)
		{
			BansForm form = new(loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void buttonBan_Click(object sender, EventArgs e)
		{
			if (comboBoxMember.SelectedIndex != -1 && dateTimePickerStartDate.Value >= DateTime.Now && dateTimePickerEndDate.Value > DateTime.Now && textBoxReason.Text != string.Empty) 
			{ 
				User memberToBan = userController.GetUserFromUsername(comboBoxMember.SelectedItem.ToString());
				DateOnly startDate = DateOnly.FromDateTime(dateTimePickerStartDate.Value);
				DateOnly endDate = DateOnly.FromDateTime(dateTimePickerEndDate.Value);
				string reason = textBoxReason.Text;
				Ban ban = new(startDate, endDate, reason, memberToBan, loggedInUser);
				if (banController.Create(ban))
				{
					MessageBox.Show("Member was banned!");
					buttonBack_Click(sender, e);
				}
			}
			else
			{
				MessageBox.Show("Please fill in all the details!");
			}
		}
	}
}
