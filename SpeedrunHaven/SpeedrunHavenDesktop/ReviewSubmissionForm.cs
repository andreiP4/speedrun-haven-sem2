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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace SpeedrunHavenDesktop
{
	public partial class ReviewSubmissionForm : Form
	{
		private User loggedInUser = null;
		private RankedSubmission rankedSubmission = null;
		private UserController userController = new UserController(new UserDAL());
		private SubmissionController submissionController = new SubmissionController(new SubmissionDAL());
		private GameController gameController = new GameController(new GameDAL());
		public ReviewSubmissionForm(User user, RankedSubmission submission)
		{
			InitializeComponent();
			loggedInUser = user;
			rankedSubmission = submission;

			labelUsername.Text = rankedSubmission.User.Username;
			labelGame.Text = rankedSubmission.Game.Name;
			labelPlatform.Text = rankedSubmission.Platform.ToString();
			labelDate.Text = rankedSubmission.Date.ToShortDateString();
			labelTime.Text = rankedSubmission.TotalTime.ToString();
			labelRank.Text = submissionController.PredictRank(rankedSubmission)[0].ToString();
			labelLink.Text = rankedSubmission.Link;
		}

        private void buttonBack_Click(object sender, EventArgs e)
        {
			PendingSubmissionsForm form = new PendingSubmissionsForm(loggedInUser);
			this.Hide();
			form.ShowDialog();
			this.Close();
        }

        private void buttonApprove_Click(object sender, EventArgs e)
        {
			rankedSubmission.Pending = false;
			rankedSubmission.Approved = true;
			rankedSubmission.Rank = submissionController.CalculateRank(rankedSubmission);
			if (submissionController.UpdateRanked(rankedSubmission))
			{
				User user = userController.GetUserFromId(rankedSubmission.User.Id);
				Game game = gameController.ReadByID(rankedSubmission.Game.ID);
				if (rankedSubmission.TotalTime < game.BestTime)
				{
					game.BestTime = rankedSubmission.TotalTime;
				}
				game.TotalTime = game.TotalTime.Add(rankedSubmission.TotalTime);
				game.NumberOfRuns++;
				if (!gameController.UserPlayedBefore(user, game))
				{
					game.NumberOfPlayers++;
				}
				gameController.Update(game);
				MessageBox.Show("Submission approved successfully!");
			}
			else
			{
				MessageBox.Show("Error approving submission.");
			}	
			buttonBack_Click(sender, e);
        }

        private void buttonReject_Click(object sender, EventArgs e)
        {
            rankedSubmission.Pending = false;
            rankedSubmission.Approved = false;
            if (submissionController.UpdateRanked(rankedSubmission))
            {
                MessageBox.Show("Submission rejected successfully!");
            }
            else
            {
                MessageBox.Show("Error rejecting submission.");
            }
            buttonBack_Click(sender, e);
        }

		private void ReviewSubmissionForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
	}
}
