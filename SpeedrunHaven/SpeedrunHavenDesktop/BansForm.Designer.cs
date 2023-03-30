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
			this.buttonPendingSubmissions = new System.Windows.Forms.Button();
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
			// buttonPendingSubmissions
			// 
			this.buttonPendingSubmissions.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.buttonPendingSubmissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonPendingSubmissions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonPendingSubmissions.ForeColor = System.Drawing.Color.White;
			this.buttonPendingSubmissions.Location = new System.Drawing.Point(5, 12);
			this.buttonPendingSubmissions.Name = "buttonPendingSubmissions";
			this.buttonPendingSubmissions.Size = new System.Drawing.Size(150, 60);
			this.buttonPendingSubmissions.TabIndex = 5;
			this.buttonPendingSubmissions.Text = "Pending submissions";
			this.buttonPendingSubmissions.UseVisualStyleBackColor = false;
			this.buttonPendingSubmissions.Click += new System.EventHandler(this.buttonPendingSubmissions_Click);
			// 
			// BansForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(784, 561);
			this.Controls.Add(this.buttonLogout);
			this.Controls.Add(this.buttonHome);
			this.Controls.Add(this.buttonMembers);
			this.Controls.Add(this.buttonGames);
			this.Controls.Add(this.buttonPendingSubmissions);
			this.Name = "BansForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BansForm";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BansForm_FormClosing);
			this.ResumeLayout(false);

		}

		#endregion

		private Button buttonLogout;
		private Button buttonHome;
		private Button buttonMembers;
		private Button buttonGames;
		private Button buttonPendingSubmissions;
	}
}