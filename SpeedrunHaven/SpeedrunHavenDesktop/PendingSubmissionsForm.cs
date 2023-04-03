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
	public partial class PendingSubmissionsForm : Form
	{
		private Admin _admin;
		public PendingSubmissionsForm(Admin admin)
		{
			InitializeComponent();
			_admin = admin;
		}

		private void PendingSubmissionsForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(_admin);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void buttonApplyFilters_Click(object sender, EventArgs e)
		{

		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{

		}

		private void buttonReview_Click(object sender, EventArgs e)
		{

		}
	}
}
