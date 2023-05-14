namespace SpeedrunHavenDesktop
{
	partial class UpdateGameForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.label1 = new System.Windows.Forms.Label();
            this.buttonUpdateGame = new System.Windows.Forms.Button();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxCompany = new System.Windows.Forms.TextBox();
            this.dateTimePickerReleaseDate = new System.Windows.Forms.DateTimePicker();
            this.textBoxTrailerLink = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxGenres = new System.Windows.Forms.TextBox();
            this.buttonShowGenres = new System.Windows.Forms.Button();
            this.checkedListBoxGenres = new System.Windows.Forms.CheckedListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonShowPlatforms = new System.Windows.Forms.Button();
            this.textBoxPlatforms = new System.Windows.Forms.TextBox();
            this.checkedListBoxPlatforms = new System.Windows.Forms.CheckedListBox();
            this.buttonBack = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxPictureLink = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(76, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 45);
            this.label1.TabIndex = 13;
            this.label1.Text = "Update a game";
            // 
            // buttonUpdateGame
            // 
            this.buttonUpdateGame.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonUpdateGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUpdateGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonUpdateGame.ForeColor = System.Drawing.Color.White;
            this.buttonUpdateGame.Location = new System.Drawing.Point(125, 475);
            this.buttonUpdateGame.Name = "buttonUpdateGame";
            this.buttonUpdateGame.Size = new System.Drawing.Size(150, 60);
            this.buttonUpdateGame.TabIndex = 14;
            this.buttonUpdateGame.Text = "Update game";
            this.buttonUpdateGame.UseVisualStyleBackColor = false;
            this.buttonUpdateGame.Visible = false;
            this.buttonUpdateGame.Click += new System.EventHandler(this.buttonUpdateGame_Click);
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(146, 100);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(196, 23);
            this.textBoxName.TabIndex = 15;
            this.textBoxName.TextChanged += new System.EventHandler(this.textBoxName_TextChanged);
            // 
            // textBoxCompany
            // 
            this.textBoxCompany.Location = new System.Drawing.Point(146, 146);
            this.textBoxCompany.Name = "textBoxCompany";
            this.textBoxCompany.Size = new System.Drawing.Size(196, 23);
            this.textBoxCompany.TabIndex = 16;
            this.textBoxCompany.TextChanged += new System.EventHandler(this.textBoxCompany_TextChanged);
            // 
            // dateTimePickerReleaseDate
            // 
            this.dateTimePickerReleaseDate.Location = new System.Drawing.Point(146, 192);
            this.dateTimePickerReleaseDate.Name = "dateTimePickerReleaseDate";
            this.dateTimePickerReleaseDate.Size = new System.Drawing.Size(196, 23);
            this.dateTimePickerReleaseDate.TabIndex = 17;
            this.dateTimePickerReleaseDate.Value = new System.DateTime(2023, 3, 31, 22, 58, 20, 0);
            this.dateTimePickerReleaseDate.ValueChanged += new System.EventHandler(this.dateTimePickerReleaseDate_ValueChanged);
            // 
            // textBoxTrailerLink
            // 
            this.textBoxTrailerLink.Location = new System.Drawing.Point(146, 238);
            this.textBoxTrailerLink.Name = "textBoxTrailerLink";
            this.textBoxTrailerLink.Size = new System.Drawing.Size(196, 23);
            this.textBoxTrailerLink.TabIndex = 18;
            this.textBoxTrailerLink.TextChanged += new System.EventHandler(this.textBoxTrailerLink_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(74, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 25);
            this.label3.TabIndex = 19;
            this.label3.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(44, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = "Company:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(19, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 25);
            this.label4.TabIndex = 21;
            this.label4.Text = "Release date:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(37, 236);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 25);
            this.label5.TabIndex = 22;
            this.label5.Text = "Trailer link:";
            // 
            // textBoxGenres
            // 
            this.textBoxGenres.Location = new System.Drawing.Point(146, 330);
            this.textBoxGenres.Name = "textBoxGenres";
            this.textBoxGenres.ReadOnly = true;
            this.textBoxGenres.Size = new System.Drawing.Size(196, 23);
            this.textBoxGenres.TabIndex = 23;
            this.textBoxGenres.TextChanged += new System.EventHandler(this.textBoxGenres_TextChanged);
            // 
            // buttonShowGenres
            // 
            this.buttonShowGenres.BackColor = System.Drawing.SystemColors.Control;
            this.buttonShowGenres.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.buttonShowGenres.FlatAppearance.BorderSize = 0;
            this.buttonShowGenres.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonShowGenres.Location = new System.Drawing.Point(307, 331);
            this.buttonShowGenres.Name = "buttonShowGenres";
            this.buttonShowGenres.Size = new System.Drawing.Size(34, 21);
            this.buttonShowGenres.TabIndex = 24;
            this.buttonShowGenres.Text = "(...)";
            this.buttonShowGenres.UseVisualStyleBackColor = false;
            this.buttonShowGenres.Click += new System.EventHandler(this.buttonShowGenres_Click);
            // 
            // checkedListBoxGenres
            // 
            this.checkedListBoxGenres.BackColor = System.Drawing.SystemColors.Control;
            this.checkedListBoxGenres.CheckOnClick = true;
            this.checkedListBoxGenres.FormattingEnabled = true;
            this.checkedListBoxGenres.Location = new System.Drawing.Point(146, 353);
            this.checkedListBoxGenres.Name = "checkedListBoxGenres";
            this.checkedListBoxGenres.Size = new System.Drawing.Size(196, 94);
            this.checkedListBoxGenres.TabIndex = 25;
            this.checkedListBoxGenres.Visible = false;
            this.checkedListBoxGenres.SelectedIndexChanged += new System.EventHandler(this.checkedListBoxGenres_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(65, 328);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 25);
            this.label6.TabIndex = 26;
            this.label6.Text = "Genres:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(44, 374);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 25);
            this.label7.TabIndex = 29;
            this.label7.Text = "Platforms:";
            // 
            // buttonShowPlatforms
            // 
            this.buttonShowPlatforms.BackColor = System.Drawing.SystemColors.Control;
            this.buttonShowPlatforms.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.buttonShowPlatforms.FlatAppearance.BorderSize = 0;
            this.buttonShowPlatforms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonShowPlatforms.Location = new System.Drawing.Point(306, 377);
            this.buttonShowPlatforms.Name = "buttonShowPlatforms";
            this.buttonShowPlatforms.Size = new System.Drawing.Size(34, 21);
            this.buttonShowPlatforms.TabIndex = 28;
            this.buttonShowPlatforms.Text = "(...)";
            this.buttonShowPlatforms.UseVisualStyleBackColor = false;
            this.buttonShowPlatforms.Click += new System.EventHandler(this.buttonShowPlatforms_Click);
            // 
            // textBoxPlatforms
            // 
            this.textBoxPlatforms.Location = new System.Drawing.Point(146, 376);
            this.textBoxPlatforms.Name = "textBoxPlatforms";
            this.textBoxPlatforms.ReadOnly = true;
            this.textBoxPlatforms.Size = new System.Drawing.Size(196, 23);
            this.textBoxPlatforms.TabIndex = 27;
            this.textBoxPlatforms.TextChanged += new System.EventHandler(this.textBoxPlatforms_TextChanged);
            // 
            // checkedListBoxPlatforms
            // 
            this.checkedListBoxPlatforms.BackColor = System.Drawing.SystemColors.Control;
            this.checkedListBoxPlatforms.CheckOnClick = true;
            this.checkedListBoxPlatforms.FormattingEnabled = true;
            this.checkedListBoxPlatforms.Location = new System.Drawing.Point(146, 398);
            this.checkedListBoxPlatforms.Name = "checkedListBoxPlatforms";
            this.checkedListBoxPlatforms.Size = new System.Drawing.Size(196, 94);
            this.checkedListBoxPlatforms.TabIndex = 30;
            this.checkedListBoxPlatforms.Visible = false;
            this.checkedListBoxPlatforms.SelectedIndexChanged += new System.EventHandler(this.checkedListBoxPlatforms_SelectedIndexChanged);
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Crimson;
            this.buttonBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonBack.ForeColor = System.Drawing.Color.White;
            this.buttonBack.Location = new System.Drawing.Point(125, 475);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(150, 60);
            this.buttonBack.TabIndex = 31;
            this.buttonBack.Text = "Go back";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Visible = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(30, 282);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 25);
            this.label8.TabIndex = 33;
            this.label8.Text = "Picture link:";
            // 
            // textBoxPictureLink
            // 
            this.textBoxPictureLink.Location = new System.Drawing.Point(146, 284);
            this.textBoxPictureLink.Name = "textBoxPictureLink";
            this.textBoxPictureLink.Size = new System.Drawing.Size(196, 23);
            this.textBoxPictureLink.TabIndex = 32;
            this.textBoxPictureLink.TextChanged += new System.EventHandler(this.textBoxPictureLink_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(124, 422);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(152, 20);
            this.label9.TabIndex = 35;
            this.label9.Text = "*All fields are required.";
            // 
            // UpdateGameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(384, 561);
            this.Controls.Add(this.checkedListBoxPlatforms);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxPictureLink);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.buttonShowPlatforms);
            this.Controls.Add(this.textBoxPlatforms);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.checkedListBoxGenres);
            this.Controls.Add(this.buttonShowGenres);
            this.Controls.Add(this.textBoxGenres);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxTrailerLink);
            this.Controls.Add(this.dateTimePickerReleaseDate);
            this.Controls.Add(this.textBoxCompany);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.buttonUpdateGame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label9);
            this.MaximizeBox = false;
            this.Name = "UpdateGameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdateGameForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddGameForm_FormClosing);
            this.Load += new System.EventHandler(this.UpdateGameForm_Load);
            this.Click += new System.EventHandler(this.CloseLists);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Button buttonUpdateGame;
        private TextBox textBoxName;
        private TextBox textBoxCompany;
        private DateTimePicker dateTimePickerReleaseDate;
        private TextBox textBoxTrailerLink;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private TextBox textBoxGenres;
        private Button buttonShowGenres;
        private CheckedListBox checkedListBoxGenres;
        private Label label6;
        private Label label7;
        private Button buttonShowPlatforms;
        private TextBox textBoxPlatforms;
        private CheckedListBox checkedListBoxPlatforms;
        private Button buttonBack;
        private Label label8;
        private TextBox textBoxPictureLink;
        private Label label9;
    }
}