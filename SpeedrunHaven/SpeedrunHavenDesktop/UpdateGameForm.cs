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
	public partial class UpdateGameForm : Form
	{
        private User loggedInUser;
        private GameController gameController = new GameController(new GameDAL());
        private Game selectedGame;
        public UpdateGameForm(User user, Game game)
        {
            InitializeComponent();
            loggedInUser = user;
            selectedGame = game;
            checkedListBoxGenres.DataSource = Enum.GetValues(typeof(EnumGenre));
            checkedListBoxPlatforms.DataSource = Enum.GetValues(typeof(EnumPlatform));
            buttonBack.Visible = true;

            textBoxName.Text = selectedGame.Name;
            textBoxCompany.Text = selectedGame.Company;
            textBoxGenres.Text = selectedGame.Genres;
            textBoxPlatforms.Text = selectedGame.Platforms; 
            textBoxTrailerLink.Text = selectedGame.TrailerLink;
            dateTimePickerReleaseDate.Value = selectedGame.ReleaseDate.ToDateTime(TimeOnly.MinValue);
            textBoxPictureLink.Text = selectedGame.PictureLink;
            textBoxBackgroundLink.Text = selectedGame.BackgroundPictureLink;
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

        private void buttonUpdateGame_Click(object sender, EventArgs e)
        {
            selectedGame.Name = textBoxName.Text;
            selectedGame.Company = textBoxCompany.Text;
            selectedGame.ReleaseDate = DateOnly.FromDateTime(dateTimePickerReleaseDate.Value);
            selectedGame.TrailerLink = textBoxTrailerLink.Text;
            selectedGame.Genres = textBoxGenres.Text;
            selectedGame.Platforms = textBoxPlatforms.Text;
            selectedGame.PictureLink = textBoxPictureLink.Text;
            selectedGame.BackgroundPictureLink = textBoxBackgroundLink.Text;
            
            if (gameController.Update(selectedGame))
            {
                MessageBox.Show("Game updated successfully!");
            }
            else
            {
                MessageBox.Show("Failed to update game.");
            }

            CheckValidState(sender, e);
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
            if (textBoxName.Text == selectedGame.Name && textBoxCompany.Text == selectedGame.Company && DateOnly.FromDateTime(dateTimePickerReleaseDate.Value) == selectedGame.ReleaseDate && textBoxTrailerLink.Text == selectedGame.TrailerLink && textBoxGenres.Text == selectedGame.Genres && textBoxPlatforms.Text == selectedGame.Platforms && textBoxPictureLink.Text == selectedGame.PictureLink && textBoxBackgroundLink.Text == selectedGame.BackgroundPictureLink)
            {
                buttonUpdateGame.Visible = false;
                buttonBack.Visible = true;
            }
            else
            {
                buttonUpdateGame.Visible = true;
                buttonBack.Visible = false;
            }
        }

        private void UpdateGameForm_Load(object sender, EventArgs e)
        {
            dateTimePickerReleaseDate.Value = selectedGame.ReleaseDate.ToDateTime(TimeOnly.MinValue);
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
