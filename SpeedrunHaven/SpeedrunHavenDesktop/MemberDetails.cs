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
	public partial class MemberDetails : Form
	{
		private User loggedInUser;
		private User member;
		public MemberDetails(User user, User admin)
		{
			InitializeComponent();
			loggedInUser = admin;
			member = user;

			labelUsername.Text = "Username: " + user.Username;
			labelEmail.Text = "Email: " + user.Email;
			labelDate.Text = "Registration date: " + user.RegistrationDate.ToShortDateString();
			if (user.Banned == true)
				labelBanned.Text = "Banned: Yes";
			else
				labelBanned.Text = "Banned: No";
			labelBio.Text = "Bio: " + user.Bio;
		}

		private void buttonBan_Click(object sender, EventArgs e)
		{
			BanMemberForm form = new(member, loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void buttonBack_Click(object sender, EventArgs e)
		{
			MembersForm form = new(loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void MemberDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
	}
}
