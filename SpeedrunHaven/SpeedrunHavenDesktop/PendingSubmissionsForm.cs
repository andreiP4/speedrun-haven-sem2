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
		private List<RankedSubmission> submissions = new(); 
		public PendingSubmissionsForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;

			Strategy strategy = new FilterPending();
			string query = strategy.Filter();

			foreach(RankedSubmission submission in submissionController.ReadAllRanked(query))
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

		private void LoadSubmission(RankedSubmission submission)
		{
			ListViewItem item = new ListViewItem(submission.Id.ToString());
			item.SubItems.Add(submission.User.Username);
			item.SubItems.Add(submission.Game.Name);
			item.SubItems.Add(submission.Platform.ToString());
			item.SubItems.Add(submission.Date.ToShortDateString());
			item.SubItems.Add(submission.TotalTime.ToString());
			listViewPendingSubmissions.Items.Add(item);
		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewPendingSubmissions.Items.Clear();	
			if (textBoxGame.Text != string.Empty || textBoxUsername.Text != string.Empty || textBoxPlatform.Text != string.Empty) 
			{
				textBoxGame.Clear();
				textBoxPlatform.Clear();
				textBoxUsername.Clear();
			}
			else
			{
				Strategy strategy = new FilterPending();
				string query = strategy.Filter();
				foreach (RankedSubmission submission in submissionController.ReadAllRanked(query))
				{
					LoadSubmission(submission);
				}
			}
		}

		private void buttonReview_Click(object sender, EventArgs e)
		{
            if (listViewPendingSubmissions.SelectedIndices.Count > 0)
            {
                int index = Convert.ToInt32(listViewPendingSubmissions.SelectedItems[0].SubItems[0].Text);
                RankedSubmission submission = submissionController.ReadRanked(index);

                ReviewSubmissionForm form = new ReviewSubmissionForm(loggedInUser, submission);
                this.Hide();
                form.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a submission!");
            }
        }

        private void buttonSubmissions_Click(object sender, EventArgs e)
        {
			SubmissionsForm form = new SubmissionsForm(loggedInUser);
			this.Hide();
			form.ShowDialog();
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

		private void Search()
		{
			string username = textBoxUsername.Text;
			string platform = textBoxPlatform.Text;
			string game = textBoxGame.Text;

			submissions = submissionController.ReadAllPendingSearch(username, platform, game).ToList();

			foreach (RankedSubmission submission in submissions)
			{
				LoadSubmission(submission);
			}
		}

		private void textBoxUsername_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void textBoxGame_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void textBoxPlatform_TextChanged(object sender, EventArgs e)
		{
			Search();
		}
	}
}
