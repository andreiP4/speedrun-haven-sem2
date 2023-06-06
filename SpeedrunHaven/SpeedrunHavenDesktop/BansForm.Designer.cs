namespace SpeedrunHavenDesktop
{
	partial class BansForm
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
			this.buttonMembers = new System.Windows.Forms.Button();
			this.buttonGames = new System.Windows.Forms.Button();
			this.buttonSubmissions = new System.Windows.Forms.Button();
			this.buttonUnban = new System.Windows.Forms.Button();
			this.groupBoxFilter = new System.Windows.Forms.GroupBox();
			this.radioButtonDate = new System.Windows.Forms.RadioButton();
			this.radioButtonEndDate = new System.Windows.Forms.RadioButton();
			this.radioButtonStartDate = new System.Windows.Forms.RadioButton();
			this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
			this.buttonClearFilters = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.textBoxUsername = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.listViewBans = new System.Windows.Forms.ListView();
			this.columnHeaderId = new System.Windows.Forms.ColumnHeader();
			this.columnHeaderUsername = new System.Windows.Forms.ColumnHeader();
			this.columnHeaderStartDate = new System.Windows.Forms.ColumnHeader();
			this.columnHeaderEndDate = new System.Windows.Forms.ColumnHeader();
			this.columnHeaderReason = new System.Windows.Forms.ColumnHeader();
			this.label1 = new System.Windows.Forms.Label();
			this.buttonBan = new System.Windows.Forms.Button();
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
			this.buttonHome.Location = new System.Drawing.Point(473, 12);
			this.buttonHome.Name = "buttonHome";
			this.buttonHome.Size = new System.Drawing.Size(150, 60);
			this.buttonHome.TabIndex = 8;
			this.buttonHome.Text = "Home";
			this.buttonHome.UseVisualStyleBackColor = false;
			this.buttonHome.Click += new System.EventHandler(this.buttonHome_Click);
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
			// buttonGames
			// 
			this.buttonGames.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.buttonGames.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonGames.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonGames.ForeColor = System.Drawing.Color.White;
			this.buttonGames.Location = new System.Drawing.Point(161, 12);
			this.buttonGames.Name = "buttonGames";
			this.buttonGames.Size = new System.Drawing.Size(150, 60);
			this.buttonGames.TabIndex = 6;
			this.buttonGames.Text = "Games";
			this.buttonGames.UseVisualStyleBackColor = false;
			this.buttonGames.Click += new System.EventHandler(this.buttonGames_Click);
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
			// buttonUnban
			// 
			this.buttonUnban.BackColor = System.Drawing.Color.SeaGreen;
			this.buttonUnban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonUnban.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonUnban.ForeColor = System.Drawing.Color.White;
			this.buttonUnban.Location = new System.Drawing.Point(242, 490);
			this.buttonUnban.Name = "buttonUnban";
			this.buttonUnban.Size = new System.Drawing.Size(150, 60);
			this.buttonUnban.TabIndex = 24;
			this.buttonUnban.Text = "Unban selected member";
			this.buttonUnban.UseVisualStyleBackColor = false;
			this.buttonUnban.Click += new System.EventHandler(this.buttonUnban_Click);
			// 
			// groupBoxFilter
			// 
			this.groupBoxFilter.BackColor = System.Drawing.Color.Transparent;
			this.groupBoxFilter.Controls.Add(this.radioButtonDate);
			this.groupBoxFilter.Controls.Add(this.radioButtonEndDate);
			this.groupBoxFilter.Controls.Add(this.radioButtonStartDate);
			this.groupBoxFilter.Controls.Add(this.dateTimePickerDate);
			this.groupBoxFilter.Controls.Add(this.buttonClearFilters);
			this.groupBoxFilter.Controls.Add(this.label3);
			this.groupBoxFilter.Controls.Add(this.textBoxUsername);
			this.groupBoxFilter.Controls.Add(this.label2);
			this.groupBoxFilter.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.groupBoxFilter.ForeColor = System.Drawing.Color.White;
			this.groupBoxFilter.Location = new System.Drawing.Point(563, 143);
			this.groupBoxFilter.Name = "groupBoxFilter";
			this.groupBoxFilter.Size = new System.Drawing.Size(216, 336);
			this.groupBoxFilter.TabIndex = 22;
			this.groupBoxFilter.TabStop = false;
			this.groupBoxFilter.Text = "Filter options";
			// 
			// radioButtonDate
			// 
			this.radioButtonDate.AutoSize = true;
			this.radioButtonDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonDate.Location = new System.Drawing.Point(57, 177);
			this.radioButtonDate.Name = "radioButtonDate";
			this.radioButtonDate.Size = new System.Drawing.Size(99, 29);
			this.radioButtonDate.TabIndex = 12;
			this.radioButtonDate.TabStop = true;
			this.radioButtonDate.Text = "No Date";
			this.radioButtonDate.UseVisualStyleBackColor = true;
			// 
			// radioButtonEndDate
			// 
			this.radioButtonEndDate.AutoSize = true;
			this.radioButtonEndDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonEndDate.Location = new System.Drawing.Point(57, 247);
			this.radioButtonEndDate.Name = "radioButtonEndDate";
			this.radioButtonEndDate.Size = new System.Drawing.Size(101, 29);
			this.radioButtonEndDate.TabIndex = 11;
			this.radioButtonEndDate.TabStop = true;
			this.radioButtonEndDate.Text = "EndDate";
			this.radioButtonEndDate.UseVisualStyleBackColor = true;
			// 
			// radioButtonStartDate
			// 
			this.radioButtonStartDate.AutoSize = true;
			this.radioButtonStartDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.radioButtonStartDate.Location = new System.Drawing.Point(57, 212);
			this.radioButtonStartDate.Name = "radioButtonStartDate";
			this.radioButtonStartDate.Size = new System.Drawing.Size(112, 29);
			this.radioButtonStartDate.TabIndex = 10;
			this.radioButtonStartDate.TabStop = true;
			this.radioButtonStartDate.Text = "Start Date";
			this.radioButtonStartDate.UseVisualStyleBackColor = true;
			// 
			// dateTimePickerDate
			// 
			this.dateTimePickerDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePickerDate.Location = new System.Drawing.Point(30, 134);
			this.dateTimePickerDate.Name = "dateTimePickerDate";
			this.dateTimePickerDate.Size = new System.Drawing.Size(155, 25);
			this.dateTimePickerDate.TabIndex = 9;
			this.dateTimePickerDate.ValueChanged += new System.EventHandler(this.dateTimePickerDate_ValueChanged);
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
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label3.Location = new System.Drawing.Point(80, 104);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(55, 25);
			this.label3.TabIndex = 2;
			this.label3.Text = "Date:";
			// 
			// textBoxUsername
			// 
			this.textBoxUsername.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.textBoxUsername.Location = new System.Drawing.Point(30, 64);
			this.textBoxUsername.Name = "textBoxUsername";
			this.textBoxUsername.Size = new System.Drawing.Size(155, 33);
			this.textBoxUsername.TabIndex = 1;
			this.textBoxUsername.TextChanged += new System.EventHandler(this.textBoxUsername_TextChanged);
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
			// listViewBans
			// 
			this.listViewBans.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderId,
            this.columnHeaderUsername,
            this.columnHeaderStartDate,
            this.columnHeaderEndDate,
            this.columnHeaderReason});
			this.listViewBans.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.listViewBans.FullRowSelect = true;
			this.listViewBans.GridLines = true;
			this.listViewBans.Location = new System.Drawing.Point(12, 155);
			this.listViewBans.Name = "listViewBans";
			this.listViewBans.Size = new System.Drawing.Size(545, 324);
			this.listViewBans.TabIndex = 21;
			this.listViewBans.UseCompatibleStateImageBehavior = false;
			this.listViewBans.View = System.Windows.Forms.View.Details;
			// 
			// columnHeaderId
			// 
			this.columnHeaderId.Text = "Empty";
			this.columnHeaderId.Width = 0;
			// 
			// columnHeaderUsername
			// 
			this.columnHeaderUsername.Text = "Username";
			this.columnHeaderUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeaderUsername.Width = 136;
			// 
			// columnHeaderStartDate
			// 
			this.columnHeaderStartDate.Text = "Start date";
			this.columnHeaderStartDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeaderStartDate.Width = 100;
			// 
			// columnHeaderEndDate
			// 
			this.columnHeaderEndDate.Text = "End date";
			this.columnHeaderEndDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeaderEndDate.Width = 100;
			// 
			// columnHeaderReason
			// 
			this.columnHeaderReason.Text = "Reason";
			this.columnHeaderReason.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.columnHeaderReason.Width = 205;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(355, 90);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(91, 45);
			this.label1.TabIndex = 20;
			this.label1.Text = "Bans";
			// 
			// buttonBan
			// 
			this.buttonBan.BackColor = System.Drawing.Color.Crimson;
			this.buttonBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonBan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonBan.ForeColor = System.Drawing.Color.White;
			this.buttonBan.Location = new System.Drawing.Point(408, 490);
			this.buttonBan.Name = "buttonBan";
			this.buttonBan.Size = new System.Drawing.Size(150, 60);
			this.buttonBan.TabIndex = 25;
			this.buttonBan.Text = "Ban a member";
			this.buttonBan.UseVisualStyleBackColor = false;
			this.buttonBan.Click += new System.EventHandler(this.buttonBan_Click);
			// 
			// BansForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(784, 561);
			this.Controls.Add(this.buttonBan);
			this.Controls.Add(this.buttonUnban);
			this.Controls.Add(this.groupBoxFilter);
			this.Controls.Add(this.listViewBans);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.buttonLogout);
			this.Controls.Add(this.buttonHome);
			this.Controls.Add(this.buttonMembers);
			this.Controls.Add(this.buttonGames);
			this.Controls.Add(this.buttonSubmissions);
			this.MaximizeBox = false;
			this.Name = "BansForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BansForm";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BansForm_FormClosing);
			this.groupBoxFilter.ResumeLayout(false);
			this.groupBoxFilter.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Button buttonLogout;
		private Button buttonHome;
		private Button buttonMembers;
		private Button buttonGames;
		private Button buttonSubmissions;
        private Button buttonUnban;
        private GroupBox groupBoxFilter;
        private Button buttonClearFilters;
        private Label label3;
        private TextBox textBoxUsername;
        private Label label2;
        private ListView listViewBans;
        private ColumnHeader columnHeaderId;
        private ColumnHeader columnHeaderUsername;
        private ColumnHeader columnHeaderStartDate;
        private ColumnHeader columnHeaderEndDate;
        private ColumnHeader columnHeaderReason;
        private Label label1;
        private DateTimePicker dateTimePickerDate;
		private RadioButton radioButtonEndDate;
		private RadioButton radioButtonStartDate;
		private RadioButton radioButtonDate;
		private Button buttonBan;
	}
}