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
	public partial class PendingSubmissionsForm : Form
	{
		private User loggedInUser;
		private SubmissionController submissionController = new(new SubmissionDAL());
		public PendingSubmissionsForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;

			foreach(Submission submission in submissionController.ReadAllPendingRanked())
			{
				LoadSubmission(submission);
			}
		}

		private void PendingSubmissionsForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(loggedInUser);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void LoadSubmission(Submission submission)
		{
			ListViewItem item = new ListViewItem(submission.Id.ToString());
			item.SubItems.Add(submission.User.Username);
			item.SubItems.Add(submission.Game.Name);
			item.SubItems.Add(submission.Platform.ToString());
			item.SubItems.Add(submission.Date.ToShortDateString());
			item.SubItems.Add(submission.TotalTime.ToString());
			listViewPendingSubmissions.Items.Add(item);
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
