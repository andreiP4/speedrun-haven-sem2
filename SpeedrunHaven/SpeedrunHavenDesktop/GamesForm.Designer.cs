namespace SpeedrunHavenDesktop
{
	partial class GamesForm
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
            this.buttonLogout = new System.Windows.Forms.Button();
            this.buttonBans = new System.Windows.Forms.Button();
            this.buttonMembers = new System.Windows.Forms.Button();
            this.buttonSubmissions = new System.Windows.Forms.Button();
            this.buttonHome = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listViewGames = new System.Windows.Forms.ListView();
            this.columnHeaderEmpty = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderName = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderCompany = new System.Windows.Forms.ColumnHeader();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.buttonClearFilters = new System.Windows.Forms.Button();
            this.buttonApplyFilters = new System.Windows.Forms.Button();
            this.textBoxCompany = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxGame = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonUpdateGame = new System.Windows.Forms.Button();
            this.buttonRemoveGame = new System.Windows.Forms.Button();
            this.buttonAddGame = new System.Windows.Forms.Button();
            this.groupBoxFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonLogout
            // 
            this.buttonLogout.BackColor = System.Drawing.Color.Brown;
            this.buttonLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonLogout.ForeColor = System.Drawing.Color.White;
            this.buttonLogout.Location = new System.Drawing.Point(629, 12);
            this.buttonLogout.Name = "buttonLogout";
            this.buttonLogout.Size = new System.Drawing.Size(150, 60);
            this.buttonLogout.TabIndex = 9;
            this.buttonLogout.Text = "Logout";
            this.buttonLogout.UseVisualStyleBackColor = false;
            this.buttonLogout.Click += new System.EventHandler(this.buttonLogout_Click);
            // 
            // buttonBans
            // 
            this.buttonBans.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonBans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBans.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonBans.ForeColor = System.Drawing.Color.White;
            this.buttonBans.Location = new System.Drawing.Point(473, 12);
            this.buttonBans.Name = "buttonBans";
            this.buttonBans.Size = new System.Drawing.Size(150, 60);
            this.buttonBans.TabIndex = 8;
            this.buttonBans.Text = "Bans";
            this.buttonBans.UseVisualStyleBackColor = false;
            this.buttonBans.Click += new System.EventHandler(this.buttonBans_Click);
            // 
            // buttonMembers
            // 
            this.buttonMembers.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMembers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonMembers.ForeColor = System.Drawing.Color.White;
            this.buttonMembers.Location = new System.Drawing.Point(317, 12);
            this.buttonMembers.Name = "buttonMembers";
            this.buttonMembers.Size = new System.Drawing.Size(150, 60);
            this.buttonMembers.TabIndex = 7;
            this.buttonMembers.Text = "Members";
            this.buttonMembers.UseVisualStyleBackColor = false;
            this.buttonMembers.Click += new System.EventHandler(this.buttonMembers_Click);
            // 
            // buttonSubmissions
            // 
            this.buttonSubmissions.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonSubmissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSubmissions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonSubmissions.ForeColor = System.Drawing.Color.White;
            this.buttonSubmissions.Location = new System.Drawing.Point(5, 12);
            this.buttonSubmissions.Name = "buttonSubmissions";
            this.buttonSubmissions.Size = new System.Drawing.Size(150, 60);
            this.buttonSubmissions.TabIndex = 5;
            this.buttonSubmissions.Text = "Submissions";
            this.buttonSubmissions.UseVisualStyleBackColor = false;
            this.buttonSubmissions.Click += new System.EventHandler(this.buttonSubmissions_Click);
            // 
            // buttonHome
            // 
            this.buttonHome.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonHome.ForeColor = System.Drawing.Color.White;
            this.buttonHome.Location = new System.Drawing.Point(161, 12);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(150, 60);
            this.buttonHome.TabIndex = 10;
            this.buttonHome.Text = "Home";
            this.buttonHome.UseVisualStyleBackColor = false;
            this.buttonHome.Click += new System.EventHandler(this.buttonHome_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(313, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 45);
            this.label1.TabIndex = 12;
            this.label1.Text = "Games list";
            // 
            // listViewGames
            // 
            this.listViewGames.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderEmpty,
            this.columnHeaderName,
            this.columnHeaderCompany});
            this.listViewGames.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.listViewGames.FullRowSelect = true;
            this.listViewGames.GridLines = true;
            this.listViewGames.Location = new System.Drawing.Point(12, 155);
            this.listViewGames.MultiSelect = false;
            this.listViewGames.Name = "listViewGames";
            this.listViewGames.Size = new System.Drawing.Size(545, 324);
            this.listViewGames.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listViewGames.TabIndex = 13;
            this.listViewGames.UseCompatibleStateImageBehavior = false;
            this.listViewGames.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderEmpty
            // 
            this.columnHeaderEmpty.Text = "Empty";
            this.columnHeaderEmpty.Width = 0;
            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "Game";
            this.columnHeaderName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderName.Width = 270;
            // 
            // columnHeaderCompany
            // 
            this.columnHeaderCompany.Text = "Company";
            this.columnHeaderCompany.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderCompany.Width = 271;
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxFilter.Controls.Add(this.buttonClearFilters);
            this.groupBoxFilter.Controls.Add(this.buttonApplyFilters);
            this.groupBoxFilter.Controls.Add(this.textBoxCompany);
            this.groupBoxFilter.Controls.Add(this.label4);
            this.groupBoxFilter.Controls.Add(this.textBoxGame);
            this.groupBoxFilter.Controls.Add(this.label3);
            this.groupBoxFilter.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxFilter.ForeColor = System.Drawing.Color.White;
            this.groupBoxFilter.Location = new System.Drawing.Point(563, 143);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(216, 336);
            this.groupBoxFilter.TabIndex = 14;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Filter options";
            // 
            // buttonClearFilters
            // 
            this.buttonClearFilters.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.buttonClearFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonClearFilters.Location = new System.Drawing.Point(30, 248);
            this.buttonClearFilters.Name = "buttonClearFilters";
            this.buttonClearFilters.Size = new System.Drawing.Size(155, 34);
            this.buttonClearFilters.TabIndex = 7;
            this.buttonClearFilters.Text = "Clear filters";
            this.buttonClearFilters.UseVisualStyleBackColor = false;
            this.buttonClearFilters.Click += new System.EventHandler(this.buttonClearFilters_Click);
            // 
            // buttonApplyFilters
            // 
            this.buttonApplyFilters.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.buttonApplyFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonApplyFilters.Location = new System.Drawing.Point(30, 208);
            this.buttonApplyFilters.Name = "buttonApplyFilters";
            this.buttonApplyFilters.Size = new System.Drawing.Size(155, 34);
            this.buttonApplyFilters.TabIndex = 6;
            this.buttonApplyFilters.Text = "Apply filters";
            this.buttonApplyFilters.UseVisualStyleBackColor = false;
            this.buttonApplyFilters.Click += new System.EventHandler(this.buttonApplyFilters_Click);
            // 
            // textBoxCompany
            // 
            this.textBoxCompany.Location = new System.Drawing.Point(30, 164);
            this.textBoxCompany.Name = "textBoxCompany";
            this.textBoxCompany.Size = new System.Drawing.Size(155, 33);
            this.textBoxCompany.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(60, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Company:";
            // 
            // textBoxGame
            // 
            this.textBoxGame.Location = new System.Drawing.Point(30, 89);
            this.textBoxGame.Name = "textBoxGame";
            this.textBoxGame.Size = new System.Drawing.Size(155, 33);
            this.textBoxGame.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(75, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Game:";
            // 
            // buttonUpdateGame
            // 
            this.buttonUpdateGame.BackColor = System.Drawing.Color.DarkOrange;
            this.buttonUpdateGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUpdateGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonUpdateGame.ForeColor = System.Drawing.Color.White;
            this.buttonUpdateGame.Location = new System.Drawing.Point(317, 490);
            this.buttonUpdateGame.Name = "buttonUpdateGame";
            this.buttonUpdateGame.Size = new System.Drawing.Size(150, 60);
            this.buttonUpdateGame.TabIndex = 15;
            this.buttonUpdateGame.Text = "Update selected game";
            this.buttonUpdateGame.UseVisualStyleBackColor = false;
            this.buttonUpdateGame.Click += new System.EventHandler(this.buttonUpdateGame_Click);
            // 
            // buttonRemoveGame
            // 
            this.buttonRemoveGame.BackColor = System.Drawing.Color.Crimson;
            this.buttonRemoveGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRemoveGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonRemoveGame.ForeColor = System.Drawing.Color.White;
            this.buttonRemoveGame.Location = new System.Drawing.Point(483, 490);
            this.buttonRemoveGame.Name = "buttonRemoveGame";
            this.buttonRemoveGame.Size = new System.Drawing.Size(150, 60);
            this.buttonRemoveGame.TabIndex = 16;
            this.buttonRemoveGame.Text = "Remove selected game";
            this.buttonRemoveGame.UseVisualStyleBackColor = false;
            this.buttonRemoveGame.Click += new System.EventHandler(this.buttonRemoveGame_Click);
            // 
            // buttonAddGame
            // 
            this.buttonAddGame.BackColor = System.Drawing.Color.SeaGreen;
            this.buttonAddGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonAddGame.ForeColor = System.Drawing.Color.White;
            this.buttonAddGame.Location = new System.Drawing.Point(151, 490);
            this.buttonAddGame.Name = "buttonAddGame";
            this.buttonAddGame.Size = new System.Drawing.Size(150, 60);
            this.buttonAddGame.TabIndex = 17;
            this.buttonAddGame.Text = "Add new game";
            this.buttonAddGame.UseVisualStyleBackColor = false;
            this.buttonAddGame.Click += new System.EventHandler(this.buttonAddGame_Click);
            // 
            // GamesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.buttonAddGame);
            this.Controls.Add(this.buttonRemoveGame);
            this.Controls.Add(this.buttonUpdateGame);
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.listViewGames);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonHome);
            this.Controls.Add(this.buttonLogout);
            this.Controls.Add(this.buttonBans);
            this.Controls.Add(this.buttonMembers);
            this.Controls.Add(this.buttonSubmissions);
            this.MaximizeBox = false;
            this.Name = "GamesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GamesForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GamesForm_FormClosing);
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private Button buttonLogout;
		private Button buttonBans;
		private Button buttonMembers;
		private Button buttonSubmissions;
		private Button buttonHome;
		private Label label1;
		private ListView listViewGames;
		private ColumnHeader columnHeaderName;
		private ColumnHeader columnHeaderCompany;
		private ColumnHeader columnHeaderEmpty;
		private GroupBox groupBoxFilter;
		private Button buttonClearFilters;
		private Button buttonApplyFilters;
		private TextBox textBoxCompany;
		private Label label4;
		private TextBox textBoxGame;
		private Label label3;
		private Button buttonUpdateGame;
		private Button buttonRemoveGame;
		private Button buttonAddGame;
	}
}