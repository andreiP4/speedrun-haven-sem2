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
			this.buttonPendingSubmissions = new System.Windows.Forms.Button();
			this.buttonGames = new System.Windows.Forms.Button();
			this.buttonMembers = new System.Windows.Forms.Button();
			this.buttonBans = new System.Windows.Forms.Button();
			this.buttonLogout = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// buttonPendingSubmissions
			// 
			this.buttonPendingSubmissions.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.buttonPendingSubmissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonPendingSubmissions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonPendingSubmissions.ForeColor = System.Drawing.Color.White;
			this.buttonPendingSubmissions.Location = new System.Drawing.Point(5, 12);
			this.buttonPendingSubmissions.Name = "buttonPendingSubmissions";
			this.buttonPendingSubmissions.Size = new System.Drawing.Size(150, 60);
			this.buttonPendingSubmissions.TabIndex = 0;
			this.buttonPendingSubmissions.Text = "Pending submissions";
			this.buttonPendingSubmissions.UseVisualStyleBackColor = false;
			this.buttonPendingSubmissions.Click += new System.EventHandler(this.buttonPendingSubmissions_Click);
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
			// LandingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(784, 561);
			this.Controls.Add(this.buttonLogout);
			this.Controls.Add(this.buttonBans);
			this.Controls.Add(this.buttonMembers);
			this.Controls.Add(this.buttonGames);
			this.Controls.Add(this.buttonPendingSubmissions);
			this.Name = "LandingForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LandingForm";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LandingForm_FormClosing);
			this.ResumeLayout(false);

		}

		#endregion

		private Button buttonPendingSubmissions;
		private Button buttonGames;
		private Button buttonMembers;
		private Button buttonBans;
		private Button buttonLogout;
	}
}