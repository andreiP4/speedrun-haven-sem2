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
		private Admin _admin;
		private GameDAL _gameDAL;
		private GameController _gameController;
		public GamesForm(Admin admin)
		{
			InitializeComponent();
			_admin = admin;
			_gameDAL = new();
			_gameController = new GameController(_gameDAL);

			foreach (Game game in _gameController.GetAll())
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

		private void buttonHome_Click(object sender, EventArgs e)
		{
			LandingForm landingForm = new LandingForm(_admin);
			this.Hide();
			landingForm.ShowDialog();
			this.Close();
		}

		private void buttonMembers_Click(object sender, EventArgs e)
		{
			MembersForm membersForm = new MembersForm(_admin);
			this.Hide();
			membersForm.ShowDialog();
			this.Close();
		}

		private void buttonBans_Click(object sender, EventArgs e)
		{
			BansForm bansForm = new BansForm(_admin);
			this.Hide();
			bansForm.ShowDialog();
			this.Close();
		}

		private void buttonAddGame_Click(object sender, EventArgs e)
		{
			AddGameForm addGameForm = new AddGameForm(_admin);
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

		private void buttonApplyFilters_Click(object sender, EventArgs e)
		{
			listViewGames.Items.Clear();
			foreach (Game game in _gameController.GetAll())
			{
				if (game.Name.Contains(textBoxGame.Text))
				{
					if (game.Company.Contains(textBoxCompany.Text))
					{
						LoadGame(game);
					}
				}
			}
		}

		private void buttonClearFilters_Click(object sender, EventArgs e)
		{
			listViewGames.Items.Clear();
			textBoxGame.Clear();
			textBoxCompany.Clear();
			foreach (Game game in _gameController.GetAll())
			{
				LoadGame(game);
			}
		}

		private void buttonRemoveGame_Click(object sender, EventArgs e)
		{
			if (listViewGames.SelectedIndices.Count > 0)
			{
				int index = Convert.ToInt32(listViewGames.SelectedItems[0].SubItems[0].Text);
				_gameDAL.Delete(_gameController.GetByID(index));
				_gameController.Remove(_gameController.GetByID(index));
				listViewGames.Items.Clear();
				foreach (Game game in _gameController.GetAll())
				{
					LoadGame(game);
				}
			}
			else
			{
				MessageBox.Show("Please select a game!");
			}
		}
	}
}
