namespace PresentationLayer
{
	partial class CheckReviewPage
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
            panel1 = new Panel();
            FlagBtn = new FontAwesome.Sharp.IconButton();
            UserNameLb = new Label();
            DeleteReviewBtn = new FontAwesome.Sharp.IconButton();
            ReviewLb = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(FlagBtn);
            panel1.Controls.Add(UserNameLb);
            panel1.Controls.Add(DeleteReviewBtn);
            panel1.Controls.Add(ReviewLb);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(871, 466);
            panel1.TabIndex = 0;
            // 
            // FlagBtn
            // 
            FlagBtn.Anchor = AnchorStyles.None;
            FlagBtn.BackColor = Color.FromArgb(244, 255, 82);
            FlagBtn.FlatAppearance.BorderSize = 0;
            FlagBtn.FlatStyle = FlatStyle.Flat;
            FlagBtn.Font = new Font("Segoe UI", 15F);
            FlagBtn.IconChar = FontAwesome.Sharp.IconChar.Flag;
            FlagBtn.IconColor = Color.Black;
            FlagBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            FlagBtn.IconSize = 40;
            FlagBtn.ImageAlign = ContentAlignment.MiddleRight;
            FlagBtn.Location = new Point(303, 382);
            FlagBtn.Name = "FlagBtn";
            FlagBtn.Size = new Size(149, 58);
            FlagBtn.TabIndex = 20;
            FlagBtn.Text = "Flag";
            FlagBtn.TextAlign = ContentAlignment.MiddleLeft;
            FlagBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            FlagBtn.UseVisualStyleBackColor = false;
            FlagBtn.Click += FlagBtn_Click;
            // 
            // UserNameLb
            // 
            UserNameLb.AutoSize = true;
            UserNameLb.BackColor = Color.FromArgb(244, 255, 82);
            UserNameLb.Font = new Font("Segoe UI", 12F);
            UserNameLb.Location = new Point(405, 9);
            UserNameLb.Name = "UserNameLb";
            UserNameLb.Size = new Size(65, 28);
            UserNameLb.TabIndex = 19;
            UserNameLb.Text = "label1";
            // 
            // DeleteReviewBtn
            // 
            DeleteReviewBtn.Anchor = AnchorStyles.None;
            DeleteReviewBtn.BackColor = Color.FromArgb(244, 255, 82);
            DeleteReviewBtn.FlatAppearance.BorderSize = 0;
            DeleteReviewBtn.FlatStyle = FlatStyle.Flat;
            DeleteReviewBtn.Font = new Font("Segoe UI", 15F);
            DeleteReviewBtn.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            DeleteReviewBtn.IconColor = Color.Black;
            DeleteReviewBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            DeleteReviewBtn.IconSize = 40;
            DeleteReviewBtn.ImageAlign = ContentAlignment.MiddleRight;
            DeleteReviewBtn.Location = new Point(514, 382);
            DeleteReviewBtn.Name = "DeleteReviewBtn";
            DeleteReviewBtn.Size = new Size(149, 58);
            DeleteReviewBtn.TabIndex = 16;
            DeleteReviewBtn.Text = "Delete";
            DeleteReviewBtn.TextAlign = ContentAlignment.MiddleLeft;
            DeleteReviewBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            DeleteReviewBtn.UseVisualStyleBackColor = false;
            DeleteReviewBtn.Click += DeleteReviewBtn_Click;
            // 
            // ReviewLb
            // 
            ReviewLb.Anchor = AnchorStyles.None;
            ReviewLb.BackColor = Color.FromArgb(244, 255, 82);
            ReviewLb.FormattingEnabled = true;
            ReviewLb.Location = new Point(19, 53);
            ReviewLb.Name = "ReviewLb";
            ReviewLb.Size = new Size(815, 304);
            ReviewLb.TabIndex = 14;
            // 
            // CheckReviewPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(119, 45, 139);
            ClientSize = new Size(997, 490);
            Controls.Add(panel1);
            Name = "CheckReviewPage";
            Text = "CheckReviewPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
		private ListBox ReviewLb;
		private FontAwesome.Sharp.IconButton DeleteReviewBtn;
		private Label UserNameLb;
		private FontAwesome.Sharp.IconButton FlagBtn;
	}
}