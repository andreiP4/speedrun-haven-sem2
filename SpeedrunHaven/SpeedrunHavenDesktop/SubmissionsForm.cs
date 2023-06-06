using ClassLibrary.BLL;
using ClassLibrary.DAL;
using ClassLibrary.Controllers;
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
	public partial class SubmissionsForm : Form
	{
		private SubmissionController submissionController = new(new SubmissionDAL());
		private User loggedInUser;
		private List<RankedSubmission> submissions = new();
		public SubmissionsForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;

            Strategy strategy = new FilterApproved();
            string query = strategy.Filter();

            foreach (RankedSubmission submission in submissionController.ReadAllRanked(query))
			{
				LoadSubmission(submission);
			}
		}

		private void SubmissionsForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void LoadSubmission(RankedSubmission submission)
		{
			ListViewItem item = new ListViewItem(submission.Id.ToString());
            item.SubItems.Add(submission.Rank.ToString());
            item.SubItems.Add(submission.User.Username);
            item.SubItems.Add(submission.Game.Name);
            item.SubItems.Add(submission.Platform.ToString());
            item.SubItems.Add(submission.Date.ToShortDateString());
            item.SubItems.Add(submission.TotalTime.ToString());
            listViewSubmissions.Items.Add(item);
        }

        private void buttonPendingSubmissions_Click(object sender, EventArgs e)
        {
			PendingSubmissionsForm form = new PendingSubmissionsForm(loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listViewSubmissions.SelectedIndices.Count > 0)
            {
                int index = Convert.ToInt32(listViewSubmissions.SelectedItems[0].SubItems[0].Text);
                RankedSubmission submission = submissionController.ReadRanked(index);

                if (submissionController.Delete(submission))
				{
					MessageBox.Show("Submission deleted successfully!");
					listViewSubmissions.Items.Clear();

                    Strategy strategy = new FilterApproved();
                    string query = strategy.Filter();

                    foreach (RankedSubmission submission1 in submissionController.ReadAllRanked(query))
                    {
                        LoadSubmission(submission1);
                    }
                }
				else
				{
					MessageBox.Show("Error deleting submission.");
				}
            }
            else
            {
                MessageBox.Show("Please select a submission!");
            }
        }

        private void buttonClearFilters_Click(object sender, EventArgs e)
        {
			listViewSubmissions.Items.Clear();
			if (textBoxGame.Text != string.Empty || textBoxUsername.Text != string.Empty || textBoxPlatform.Text != string.Empty)
			{
				textBoxGame.Clear();
				textBoxPlatform.Clear();
				textBoxUsername.Clear();
			}
			else
			{
				Strategy strategy = new FilterApproved();
				string query = strategy.Filter();
				foreach (RankedSubmission submission in submissionController.ReadAllRanked(query))
				{
					LoadSubmission(submission);
				}
			}
		}

		private void textBoxPlatform_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void textBoxGame_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void textBoxUsername_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void Search()
		{
			string username = textBoxUsername.Text;
			string platform = textBoxPlatform.Text;
			string game = textBoxGame.Text;

			submissions = submissionController.ReadAllApprovedSearch(username, platform, game).ToList();

			foreach (RankedSubmission submission in submissions)
			{
				LoadSubmission(submission);
			}
		}
	}
}
