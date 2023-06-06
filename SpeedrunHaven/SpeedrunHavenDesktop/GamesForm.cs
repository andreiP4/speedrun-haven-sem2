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
	public partial class GamesForm : Form
	{
		private User loggedInUser;
		private GameController gameController = new(new GameDAL());
		private List<Game> games= new List<Game>();
		public GamesForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;

			foreach (Game game in gameController.ReadAll())
			{
				LoadGame(game);
			}
		}

		private void GamesForm_FormClosing(object sender, FormClosingEventArgs e)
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

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(loggedInUser);
			this.Hide();
			landingForm.ShowDialog();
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

		private void buttonAddGame_Click(object sender, EventArgs e)
		{
			AddGameForm addGameForm = new AddGameForm(loggedInUser);
			this.Hide();
			addGameForm.ShowDialog();
			this.Close();
		}

		private void LoadGame(Game game)
		{
			ListViewItem item = new ListViewItem(game.ID.ToString());
			item.SubItems.Add(game.Name);
			item.SubItems.Add(game.Company);
			listViewGames.Items.Add(item);
		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewGames.Items.Clear();
			if (textBoxGame.Text != string.Empty || textBoxCompany.Text != string.Empty)
			{
				textBoxGame.Clear();
				textBoxCompany.Clear();
			}
			else
			{
				foreach (Game game in gameController.ReadAll())
				{
					LoadGame(game);
				}
			}
		}

		private void buttonRemoveGame_Click(object sender, EventArgs e)
		{
			if (listViewGames.SelectedIndices.Count > 0)
			{
				int index = Convert.ToInt32(listViewGames.SelectedItems[0].SubItems[0].Text);
				gameController.Delete(gameController.ReadByID(index));
				listViewGames.Items.Clear();
				foreach (Game game in gameController.ReadAll())
				{
					LoadGame(game);
				}
			}
			else
			{
				MessageBox.Show("Please select a game!");
			}
		}

        private void buttonUpdateGame_Click(object sender, EventArgs e)
        {
            if (listViewGames.SelectedIndices.Count > 0)
            {
                int index = Convert.ToInt32(listViewGames.SelectedItems[0].SubItems[0].Text);
                Game game = gameController.ReadByID(index);
                
				UpdateGameForm form = new UpdateGameForm(loggedInUser, game);
				this.Hide();
				form.ShowDialog();
				this.Close();
            }
            else
            {
                MessageBox.Show("Please select a game!");
            }
        }

		private void textBoxGame_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void textBoxCompany_TextChanged(object sender, EventArgs e)
		{
			Search();
		}

		private void Search()
		{
			listViewGames.Items.Clear();
			string game = textBoxGame.Text;
			string company = textBoxCompany.Text;

			games = gameController.ReadAllSearch(game, company).ToList();

			foreach (Game g in games)
			{
				LoadGame(g);
			}

		}
	}
}
