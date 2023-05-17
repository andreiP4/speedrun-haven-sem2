namespace SpeedrunHavenDesktop
{
	partial class PendingSubmissionsForm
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
            this.buttonHome = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listViewPendingSubmissions = new System.Windows.Forms.ListView();
            this.columnHeaderId = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderRank = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderUsername = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderGame = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderPlatform = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderDate = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderTime = new System.Windows.Forms.ColumnHeader();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.buttonClearFilters = new System.Windows.Forms.Button();
            this.buttonApplyFilters = new System.Windows.Forms.Button();
            this.textBoxPlatform = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxGame = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonReview = new System.Windows.Forms.Button();
            this.buttonSubmissions = new System.Windows.Forms.Button();
            this.buttonBans = new System.Windows.Forms.Button();
            this.buttonMembers = new System.Windows.Forms.Button();
            this.buttonGames = new System.Windows.Forms.Button();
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
            // buttonHome
            // 
            this.buttonHome.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonHome.ForeColor = System.Drawing.Color.White;
            this.buttonHome.Location = new System.Drawing.Point(5, 12);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(150, 60);
            this.buttonHome.TabIndex = 5;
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
            this.label1.Location = new System.Drawing.Point(240, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 45);
            this.label1.TabIndex = 11;
            this.label1.Text = "Pending submissions";
            // 
            // listViewPendingSubmissions
            // 
            this.listViewPendingSubmissions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderId,
            this.columnHeaderRank,
            this.columnHeaderUsername,
            this.columnHeaderGame,
            this.columnHeaderPlatform,
            this.columnHeaderDate,
            this.columnHeaderTime});
            this.listViewPendingSubmissions.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.listViewPendingSubmissions.FullRowSelect = true;
            this.listViewPendingSubmissions.GridLines = true;
            this.listViewPendingSubmissions.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewPendingSubmissions.Location = new System.Drawing.Point(12, 155);
            this.listViewPendingSubmissions.MultiSelect = false;
            this.listViewPendingSubmissions.Name = "listViewPendingSubmissions";
            this.listViewPendingSubmissions.Size = new System.Drawing.Size(545, 324);
            this.listViewPendingSubmissions.TabIndex = 12;
            this.listViewPendingSubmissions.UseCompatibleStateImageBehavior = false;
            this.listViewPendingSubmissions.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderId
            // 
            this.columnHeaderId.Text = "Empty";
            this.columnHeaderId.Width = 0;
            // 
            // columnHeaderRank
            // 
            this.columnHeaderRank.Text = "Rank";
            this.columnHeaderRank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderRank.Width = 61;
            // 
            // columnHeaderUsername
            // 
            this.columnHeaderUsername.Text = "Username";
            this.columnHeaderUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderUsername.Width = 100;
            // 
            // columnHeaderGame
            // 
            this.columnHeaderGame.Text = "Game";
            this.columnHeaderGame.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderGame.Width = 110;
            // 
            // columnHeaderPlatform
            // 
            this.columnHeaderPlatform.Text = "Platform";
            this.columnHeaderPlatform.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderPlatform.Width = 90;
            // 
            // columnHeaderDate
            // 
            this.columnHeaderDate.Text = "Date";
            this.columnHeaderDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderDate.Width = 80;
            // 
            // columnHeaderTime
            // 
            this.columnHeaderTime.Text = "Total Time";
            this.columnHeaderTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderTime.Width = 100;
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxFilter.Controls.Add(this.buttonClearFilters);
            this.groupBoxFilter.Controls.Add(this.buttonApplyFilters);
            this.groupBoxFilter.Controls.Add(this.textBoxPlatform);
            this.groupBoxFilter.Controls.Add(this.label4);
            this.groupBoxFilter.Controls.Add(this.textBoxGame);
            this.groupBoxFilter.Controls.Add(this.label3);
            this.groupBoxFilter.Controls.Add(this.textBoxUsername);
            this.groupBoxFilter.Controls.Add(this.label2);
            this.groupBoxFilter.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxFilter.ForeColor = System.Drawing.Color.White;
            this.groupBoxFilter.Location = new System.Drawing.Point(563, 143);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(216, 336);
            this.groupBoxFilter.TabIndex = 13;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Filter options";
            // 
            // buttonClearFilters
            // 
            this.buttonClearFilters.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.buttonClearFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonClearFilters.Location = new System.Drawing.Point(30, 293);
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
            this.buttonApplyFilters.Location = new System.Drawing.Point(30, 253);
            this.buttonApplyFilters.Name = "buttonApplyFilters";
            this.buttonApplyFilters.Size = new System.Drawing.Size(155, 34);
            this.buttonApplyFilters.TabIndex = 6;
            this.buttonApplyFilters.Text = "Apply filters";
            this.buttonApplyFilters.UseVisualStyleBackColor = false;
            this.buttonApplyFilters.Click += new System.EventHandler(this.buttonApplyFilters_Click);
            // 
            // textBoxPlatform
            // 
            this.textBoxPlatform.Location = new System.Drawing.Point(30, 209);
            this.textBoxPlatform.Name = "textBoxPlatform";
            this.textBoxPlatform.Size = new System.Drawing.Size(155, 33);
            this.textBoxPlatform.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(64, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Platform:";
            // 
            // textBoxGame
            // 
            this.textBoxGame.Location = new System.Drawing.Point(30, 134);
            this.textBoxGame.Name = "textBoxGame";
            this.textBoxGame.Size = new System.Drawing.Size(155, 33);
            this.textBoxGame.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(75, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Game:";
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Location = new System.Drawing.Point(30, 64);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(155, 33);
            this.textBoxUsername.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(57, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Username:";
            // 
            // buttonReview
            // 
            this.buttonReview.BackColor = System.Drawing.Color.SeaGreen;
            this.buttonReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReview.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonReview.ForeColor = System.Drawing.Color.White;
            this.buttonReview.Location = new System.Drawing.Point(408, 490);
            this.buttonReview.Name = "buttonReview";
            this.buttonReview.Size = new System.Drawing.Size(150, 60);
            this.buttonReview.TabIndex = 14;
            this.buttonReview.Text = "Review selected submission";
            this.buttonReview.UseVisualStyleBackColor = false;
            this.buttonReview.Click += new System.EventHandler(this.buttonReview_Click);
            // 
            // buttonSubmissions
            // 
            this.buttonSubmissions.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonSubmissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSubmissions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonSubmissions.ForeColor = System.Drawing.Color.White;
            this.buttonSubmissions.Location = new System.Drawing.Point(242, 490);
            this.buttonSubmissions.Name = "buttonSubmissions";
            this.buttonSubmissions.Size = new System.Drawing.Size(150, 60);
            this.buttonSubmissions.TabIndex = 19;
            this.buttonSubmissions.Text = "View all submissions";
            this.buttonSubmissions.UseVisualStyleBackColor = false;
            this.buttonSubmissions.Click += new System.EventHandler(this.buttonSubmissions_Click);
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
            this.buttonBans.TabIndex = 22;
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
            this.buttonMembers.TabIndex = 21;
            this.buttonMembers.Text = "Members";
            this.buttonMembers.UseVisualStyleBackColor = false;
            this.buttonMembers.Click += new System.EventHandler(this.buttonMembers_Click);
            // 
            // buttonGames
            // 
            this.buttonGames.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.buttonGames.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonGames.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonGames.ForeColor = System.Drawing.Color.White;
            this.buttonGames.Location = new System.Drawing.Point(161, 12);
            this.buttonGames.Name = "buttonGames";
            this.buttonGames.Size = new System.Drawing.Size(150, 60);
            this.buttonGames.TabIndex = 20;
            this.buttonGames.Text = "Games";
            this.buttonGames.UseVisualStyleBackColor = false;
            this.buttonGames.Click += new System.EventHandler(this.buttonGames_Click);
            // 
            // PendingSubmissionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.buttonBans);
            this.Controls.Add(this.buttonMembers);
            this.Controls.Add(this.buttonGames);
            this.Controls.Add(this.buttonSubmissions);
            this.Controls.Add(this.buttonReview);
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.listViewPendingSubmissions);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonLogout);
            this.Controls.Add(this.buttonHome);
            this.MaximizeBox = false;
            this.Name = "PendingSubmissionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PendingSubmissionsForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PendingSubmissionsForm_FormClosing);
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private Button buttonLogout;
		private Button buttonHome;
		private Label label1;
		private ListView listViewPendingSubmissions;
		private ColumnHeader columnHeaderRank;
		private ColumnHeader columnHeaderUsername;
		private ColumnHeader columnHeaderGame;
		private ColumnHeader columnHeaderPlatform;
		private ColumnHeader columnHeaderDate;
		private ColumnHeader columnHeaderTime;
		private GroupBox groupBoxFilter;
		private Button buttonClearFilters;
		private Button buttonApplyFilters;
		private TextBox textBoxPlatform;
		private Label label4;
		private TextBox textBoxGame;
		private Label label3;
		private TextBox textBoxUsername;
		private Label label2;
		private Button buttonReview;
		private ColumnHeader columnHeaderId;
        private Button buttonSubmissions;
        private Button buttonBans;
        private Button buttonMembers;
        private Button buttonGames;
    }
}