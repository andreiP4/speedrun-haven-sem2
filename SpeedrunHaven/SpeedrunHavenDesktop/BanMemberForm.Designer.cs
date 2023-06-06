namespace SpeedrunHavenDesktop
{
	partial class BanMemberForm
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
			this.buttonBan = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.buttonBack = new System.Windows.Forms.Button();
			this.labelChoice = new System.Windows.Forms.Label();
			this.comboBoxMember = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.dateTimePickerStartDate = new System.Windows.Forms.DateTimePicker();
			this.dateTimePickerEndDate = new System.Windows.Forms.DateTimePicker();
			this.textBoxReason = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// buttonBan
			// 
			this.buttonBan.BackColor = System.Drawing.Color.Crimson;
			this.buttonBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonBan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonBan.ForeColor = System.Drawing.Color.White;
			this.buttonBan.Location = new System.Drawing.Point(208, 472);
			this.buttonBan.Name = "buttonBan";
			this.buttonBan.Size = new System.Drawing.Size(120, 60);
			this.buttonBan.TabIndex = 68;
			this.buttonBan.Text = "Ban this member";
			this.buttonBan.UseVisualStyleBackColor = false;
			this.buttonBan.Click += new System.EventHandler(this.buttonBan_Click);
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(12, 29);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(360, 45);
			this.label1.TabIndex = 61;
			this.label1.Text = "Ban a member";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// buttonBack
			// 
			this.buttonBack.BackColor = System.Drawing.Color.MediumSlateBlue;
			this.buttonBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.buttonBack.ForeColor = System.Drawing.Color.White;
			this.buttonBack.Location = new System.Drawing.Point(72, 472);
			this.buttonBack.Name = "buttonBack";
			this.buttonBack.Size = new System.Drawing.Size(120, 60);
			this.buttonBack.TabIndex = 67;
			this.buttonBack.Text = "Go back";
			this.buttonBack.UseVisualStyleBackColor = false;
			this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
			// 
			// labelChoice
			// 
			this.labelChoice.BackColor = System.Drawing.Color.Transparent;
			this.labelChoice.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.labelChoice.ForeColor = System.Drawing.Color.White;
			this.labelChoice.Location = new System.Drawing.Point(12, 97);
			this.labelChoice.Name = "labelChoice";
			this.labelChoice.Size = new System.Drawing.Size(360, 25);
			this.labelChoice.TabIndex = 62;
			this.labelChoice.Text = "Select a member:";
			this.labelChoice.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// comboBoxMember
			// 
			this.comboBoxMember.BackColor = System.Drawing.SystemColors.Window;
			this.comboBoxMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBoxMember.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.comboBoxMember.FormattingEnabled = true;
			this.comboBoxMember.Location = new System.Drawing.Point(95, 125);
			this.comboBoxMember.Name = "comboBoxMember";
			this.comboBoxMember.Size = new System.Drawing.Size(200, 33);
			this.comboBoxMember.TabIndex = 69;
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(12, 170);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(360, 25);
			this.label2.TabIndex = 70;
			this.label2.Text = "Start date:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(12, 243);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(360, 25);
			this.label3.TabIndex = 72;
			this.label3.Text = "End date:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(12, 316);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(360, 25);
			this.label4.TabIndex = 74;
			this.label4.Text = "Reason:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// dateTimePickerStartDate
			// 
			this.dateTimePickerStartDate.CalendarFont = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePickerStartDate.CustomFormat = "";
			this.dateTimePickerStartDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePickerStartDate.Location = new System.Drawing.Point(95, 198);
			this.dateTimePickerStartDate.Name = "dateTimePickerStartDate";
			this.dateTimePickerStartDate.Size = new System.Drawing.Size(200, 33);
			this.dateTimePickerStartDate.TabIndex = 75;
			// 
			// dateTimePickerEndDate
			// 
			this.dateTimePickerEndDate.CalendarFont = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePickerEndDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.dateTimePickerEndDate.Location = new System.Drawing.Point(95, 271);
			this.dateTimePickerEndDate.Name = "dateTimePickerEndDate";
			this.dateTimePickerEndDate.Size = new System.Drawing.Size(200, 33);
			this.dateTimePickerEndDate.TabIndex = 76;
			// 
			// textBoxReason
			// 
			this.textBoxReason.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.textBoxReason.Location = new System.Drawing.Point(95, 344);
			this.textBoxReason.Multiline = true;
			this.textBoxReason.Name = "textBoxReason";
			this.textBoxReason.Size = new System.Drawing.Size(200, 100);
			this.textBoxReason.TabIndex = 77;
			// 
			// BanMemberForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::SpeedrunHavenDesktop.Properties.Resources.gold_background1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(384, 561);
			this.Controls.Add(this.textBoxReason);
			this.Controls.Add(this.dateTimePickerEndDate);
			this.Controls.Add(this.dateTimePickerStartDate);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.comboBoxMember);
			this.Controls.Add(this.buttonBan);
			this.Controls.Add(this.labelChoice);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.buttonBack);
			this.MaximizeBox = false;
			this.Name = "BanMemberForm";
			this.Text = "BanMemberForm";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BanMemberForm_FormClosing);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Button buttonBan;
		private Label label1;
		private Button buttonBack;
		private Label labelChoice;
		private ComboBox comboBoxMember;
		private Label label2;
		private Label label3;
		private Label label4;
		private DateTimePicker dateTimePickerStartDate;
		private DateTimePicker dateTimePickerEndDate;
		private TextBox textBoxReason;
	}
}