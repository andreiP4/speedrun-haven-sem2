namespace SpeedrunHavenDesktop
{
	partial class LandingForm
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
			this.buttonSubmissions = new System.Windows.Forms.Button();
			this.buttonGames = new System.Windows.Forms.Button();
			this.buttonMembers = new System.Windows.Forms.Button();
			this.buttonBans = new System.Windows.Forms.Button();
			this.buttonLogout = new System.Windows.Forms.Button();
			this.labelWelcome = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.buttonPendingSubmissions = new System.Windows.Forms.Button();
			this.labelNrSubmissions = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.buttonViewBans = new System.Windows.Forms.Button();
			this.labelActiveBans = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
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
			this.buttonSubmissions.TabIndex = 0;
			this.buttonSubmissions.Text = "Submissions";
			this.buttonSubmissions.UseVisualStyleBackColor = false;
			this.buttonSubmissions.Click += new System.EventHandler(this.buttonSubmissions_Click);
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
			this.buttonGames.TabIndex = 1;
			this.buttonGames.Text = "Games";
			this.buttonGames.UseVisualStyleBackColor = false;
			this.buttonGames.Click += new System.EventHandler(this.buttonGames_Click);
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
			this.buttonMembers.TabIndex = 2;
			this.buttonMembers.Text = "Members";
			this.buttonMembers.UseVisualStyleBackColor = false;
			this.buttonMembers.Click += new System.EventHandler(this.buttonMembers_Click);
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
			this.buttonBans.TabIndex = 3;
			this.buttonBans.Text = "Bans";
			this.buttonBans.UseVisualStyleBackColor = false;
			this.buttonBans.Click += new System.EventHandler(this.buttonBans_Click);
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
			this.buttonLogout.TabIndex = 4;
			this.buttonLogout.Text = "Logout";
			this.buttonLogout.UseVisualStyleBackColor = false;
			this.buttonLogout.Click += new System.EventHandler(this.buttonLogout_Click);
			// 
			// labelWelcome
			// 
			this.labelWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.labelWelcome.BackColor = System.Drawing.Color.Transparent;
			this.labelWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
			this.labelWelcome.ForeColor = System.Drawing.Color.White;
			this.labelWelcome.Location = new System.Drawing.Point(12, 90);
			this.labelWelcome.Name = "labelWelcome";
			this.labelWelcome.Size = new System.Drawing.Size(760, 45);
			this.labelWelcome.TabIndex = 5;
			this.labelWelcome.Text = "Welcome, !";
			this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.Transparent;
			this.groupBox1.Controls.Add(this.buttonPendingSubmissions);
			this.groupBox1.Controls.Add(this.labelNrSubmissions);
			this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.groupBox1.ForeColor = System.Drawing.Color.White;
			this.groupBox1.Location = new System.Drawing.Point(12, 208);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(380, 200);
			this.groupBox1.TabIndex = 8;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Pending submissions";
			// 
			// buttonPendingSubmissions
			// 
			this.buttonPendingSubmissions.BackColor = System.Drawing.Color.SeaGreen;
			this.buttonPendingSubmissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonPendingSubmissions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonPendingSubmissions.Location = new System.Drawing.Point(127, 120);
			this.buttonPendingSubmissions.Name = "buttonPendingSubmissions";
			this.buttonPendingSubmissions.Size = new System.Drawing.Size(126, 62);
			this.buttonPendingSubmissions.TabIndex = 1;
			this.buttonPendingSubmissions.Text = "View pending submissions";
			this.buttonPendingSubmissions.UseVisualStyleBackColor = false;
			this.buttonPendingSubmissions.Click += new System.EventHandler(this.buttonPendingSubmissions_Click);
			// 
			// labelNrSubmissions
			// 
			this.labelNrSubmissions.AutoSize = true;
			this.labelNrSubmissions.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.labelNrSubmissions.Location = new System.Drawing.Point(29, 50);
			this.labelNrSubmissions.Name = "labelNrSubmissions";
			this.labelNrSubmissions.Size = new System.Drawing.Size(322, 60);
			this.labelNrSubmissions.TabIndex = 0;
			this.labelNrSubmissions.Text = "There are x pending submissions!\r\nReview them now!\r\n";
			this.labelNrSubmissions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// groupBox2
			// 
			this.groupBox2.BackColor = System.Drawing.Color.Transparent;
			this.groupBox2.Controls.Add(this.buttonViewBans);
			this.groupBox2.Controls.Add(this.labelActiveBans);
			this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.groupBox2.ForeColor = System.Drawing.Color.White;
			this.groupBox2.Location = new System.Drawing.Point(398, 208);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(380, 200);
			this.groupBox2.TabIndex = 9;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Information about bans";
			// 
			// buttonViewBans
			// 
			this.buttonViewBans.BackColor = System.Drawing.Color.SeaGreen;
			this.buttonViewBans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonViewBans.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonViewBans.Location = new System.Drawing.Point(127, 120);
			this.buttonViewBans.Name = "buttonViewBans";
			this.buttonViewBans.Size = new System.Drawing.Size(126, 62);
			this.buttonViewBans.TabIndex = 2;
			this.buttonViewBans.Text = "View bans";
			this.buttonViewBans.UseVisualStyleBackColor = false;
			this.buttonViewBans.Click += new System.EventHandler(this.buttonBans_Click);
			// 
			// labelActiveBans
			// 
			this.labelActiveBans.AutoSize = true;
			this.labelActiveBans.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.labelActiveBans.Location = new System.Drawing.Point(29, 50);
			this.labelActiveBans.Name = "labelActiveBans";
			this.labelActiveBans.Size = new System.Drawing.Size(322, 60);
			this.labelActiveBans.TabIndex = 0;
			this.labelActiveBans.Text = "Currently, there are x active bans.\r\nIn total, there have been y bans.";
			// 
			// LandingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(784, 561);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.labelWelcome);
			this.Controls.Add(this.buttonLogout);
			this.Controls.Add(this.buttonBans);
			this.Controls.Add(this.buttonMembers);
			this.Controls.Add(this.buttonGames);
			this.Controls.Add(this.buttonSubmissions);
			this.MaximizeBox = false;
			this.Name = "LandingForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LandingForm";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LandingForm_FormClosing);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private Button buttonSubmissions;
		private Button buttonGames;
		private Button buttonMembers;
		private Button buttonBans;
		private Button buttonLogout;
		private Label labelWelcome;
		private GroupBox groupBox1;
		private GroupBox groupBox2;
		private Button buttonPendingSubmissions;
		private Label labelNrSubmissions;
		private Button buttonViewBans;
		private Label labelActiveBans;
	}
}