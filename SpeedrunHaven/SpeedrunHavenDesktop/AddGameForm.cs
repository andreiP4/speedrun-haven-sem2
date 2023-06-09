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
	public partial class AddGameForm : Form
	{
		private User loggedInUser;
		private GameController gameController = new GameController(new GameDAL());
		public AddGameForm(User user)
		{
			InitializeComponent();
			loggedInUser = user;
			checkedListBoxGenres.DataSource = Enum.GetValues(typeof(EnumGenre));
			checkedListBoxPlatforms.DataSource = Enum.GetValues(typeof(EnumPlatform));
			buttonBack.Visible = true;
			ClearPage();
		}

		private void buttonShowGenres_Click(object sender, EventArgs e)
		{			
			if (checkedListBoxPlatforms.Visible)
				checkedListBoxPlatforms.Visible = false;

			if (checkedListBoxGenres.Visible == false)
			{
				textBoxPlatforms.Visible = false;
				buttonShowPlatforms.Visible = false;
				checkedListBoxGenres.Visible = true;
			}
			else
			{
				textBoxPlatforms.Visible = true;
				buttonShowPlatforms.Visible = true;
				checkedListBoxGenres.Visible = false;
			}
			
		}

		private void buttonShowPlatforms_Click(object sender, EventArgs e)
		{
			if (checkedListBoxGenres.Visible)
				checkedListBoxGenres.Visible = false;

			if (checkedListBoxPlatforms.Visible == false)
				checkedListBoxPlatforms.Visible = true;
			else
				checkedListBoxPlatforms.Visible = false;
		}

		private void CloseLists(object sender, EventArgs e)
		{
			if (checkedListBoxGenres.Visible)
				buttonShowGenres_Click(sender, e);
			if (checkedListBoxPlatforms.Visible)
				buttonShowPlatforms_Click(sender, e);
		}

		private void checkedListBoxGenres_SelectedIndexChanged(object sender, EventArgs e)
		{
			textBoxGenres.Text = string.Empty;
			if (checkedListBoxGenres.CheckedItems.Count > 0)
			{
				textBoxGenres.Text = checkedListBoxGenres.CheckedItems[0].ToString();

				for (int i = 1; i < checkedListBoxGenres.CheckedItems.Count; i++)
				{
					textBoxGenres.Text += ", " + checkedListBoxGenres.CheckedItems[i].ToString();
				}
			}
		}

		private void checkedListBoxPlatforms_SelectedIndexChanged(object sender, EventArgs e)
		{
			textBoxPlatforms.Text = string.Empty;
			if (checkedListBoxPlatforms.CheckedItems.Count > 0)
			{
				textBoxPlatforms.Text = checkedListBoxPlatforms.CheckedItems[0].ToString();

				for (int i = 1; i < checkedListBoxPlatforms.CheckedItems.Count; i++)
				{
					textBoxPlatforms.Text += ", " + checkedListBoxPlatforms.CheckedItems[i].ToString();
				}
			}
		}

		private void ClearPage()
		{
			textBoxName.Text = string.Empty;
			textBoxCompany.Text = string.Empty;
			dateTimePickerReleaseDate.Text = string.Empty;
			textBoxTrailerLink.Text = string.Empty;
			textBoxGenres.Text = string.Empty;
			textBoxPlatforms.Text = string.Empty;
			textBoxPictureLink.Text = string.Empty;
			textBoxBackgroundLink.Text = string.Empty;

			foreach (int i in checkedListBoxGenres.CheckedIndices)
			{
				checkedListBoxGenres.SetItemCheckState(i, CheckState.Unchecked);
			}

			foreach (int i in checkedListBoxPlatforms.CheckedIndices)
			{
				checkedListBoxPlatforms.SetItemCheckState(i, CheckState.Unchecked);
			}
			buttonAddGame.Visible = false;
			buttonBack.Visible = true;
			checkedListBoxGenres.Visible = false;
			checkedListBoxPlatforms.Visible = false;
		}

		private void buttonAddGame_Click(object sender, EventArgs e)
		{
			Game game = new Game(textBoxName.Text, textBoxCompany.Text, DateOnly.FromDateTime(dateTimePickerReleaseDate.Value), textBoxTrailerLink.Text, textBoxGenres.Text, textBoxPlatforms.Text, textBoxPictureLink.Text, textBoxBackgroundLink.Text);
			if (gameController.Create(game))
			{
				MessageBox.Show("Game added successfully!");
			}
			else
			{
				MessageBox.Show("Failed to add game.");
			}
			ClearPage();
		}

		private void textBoxName_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void buttonBack_Click(object sender, EventArgs e)
		{
			GamesForm gamesForm = new GamesForm(loggedInUser);
			this.Hide();
			gamesForm.ShowDialog();
			this.Close();
		}

		private void AddGameForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void textBoxCompany_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void dateTimePickerReleaseDate_ValueChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void textBoxTrailerLink_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void textBoxGenres_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void textBoxPlatforms_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}

		private void CheckValidState(object sender, EventArgs e)
		{
			if (textBoxName.Text.Length > 0 && textBoxCompany.Text.Length > 0 && dateTimePickerReleaseDate.Value.ToString().Length > 0 && textBoxTrailerLink.Text.Length > 0 && textBoxGenres.Text.Length > 0 && textBoxPlatforms.Text.Length > 0 && textBoxPictureLink.Text.Length > 0 && textBoxBackgroundLink.Text.Length >0)
			{
				buttonAddGame.Visible = true;
				buttonBack.Visible = false;
			}
			else
			{
				buttonAddGame.Visible = false;
				buttonBack.Visible = true;
			}
		}

        private void textBoxPictureLink_TextChanged(object sender, EventArgs e)
        {
            CheckValidState(sender, e);
        }

		private void textBoxBackgroundLink_TextChanged(object sender, EventArgs e)
		{
			CheckValidState(sender, e);
		}
	}
}
