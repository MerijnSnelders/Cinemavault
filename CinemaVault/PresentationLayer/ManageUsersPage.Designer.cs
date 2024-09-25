namespace PresentationLayer
{
    partial class ManageUsersPage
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
            LastNameTb = new TextBox();
            ConfirmUpdateBtn = new FontAwesome.Sharp.IconButton();
            FirstNameTb = new TextBox();
            EmailTb = new TextBox();
            UserNameTb = new TextBox();
            DescriptionTb = new TextBox();
            UpdateUserBtn = new FontAwesome.Sharp.IconButton();
            DeleteUserBtn = new FontAwesome.Sharp.IconButton();
            CheckReviewsBtn = new FontAwesome.Sharp.IconButton();
            UserLb = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(LastNameTb);
            panel1.Controls.Add(ConfirmUpdateBtn);
            panel1.Controls.Add(FirstNameTb);
            panel1.Controls.Add(EmailTb);
            panel1.Controls.Add(UserNameTb);
            panel1.Controls.Add(DescriptionTb);
            panel1.Controls.Add(UpdateUserBtn);
            panel1.Controls.Add(DeleteUserBtn);
            panel1.Controls.Add(CheckReviewsBtn);
            panel1.Controls.Add(UserLb);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 426);
            panel1.TabIndex = 0;
            // 
            // LastNameTb
            // 
            LastNameTb.Anchor = AnchorStyles.None;
            LastNameTb.BackColor = Color.FromArgb(244, 255, 82);
            LastNameTb.Enabled = false;
            LastNameTb.Location = new Point(499, 211);
            LastNameTb.Name = "LastNameTb";
            LastNameTb.Size = new Size(125, 27);
            LastNameTb.TabIndex = 22;
            LastNameTb.Visible = false;
            // 
            // ConfirmUpdateBtn
            // 
            ConfirmUpdateBtn.Anchor = AnchorStyles.None;
            ConfirmUpdateBtn.BackColor = Color.FromArgb(244, 255, 82);
            ConfirmUpdateBtn.FlatAppearance.BorderSize = 0;
            ConfirmUpdateBtn.FlatStyle = FlatStyle.Flat;
            ConfirmUpdateBtn.IconChar = FontAwesome.Sharp.IconChar.Check;
            ConfirmUpdateBtn.IconColor = Color.Black;
            ConfirmUpdateBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ConfirmUpdateBtn.IconSize = 30;
            ConfirmUpdateBtn.ImageAlign = ContentAlignment.MiddleRight;
            ConfirmUpdateBtn.Location = new Point(499, 379);
            ConfirmUpdateBtn.Name = "ConfirmUpdateBtn";
            ConfirmUpdateBtn.Size = new Size(102, 36);
            ConfirmUpdateBtn.TabIndex = 21;
            ConfirmUpdateBtn.Text = "Confirm";
            ConfirmUpdateBtn.TextAlign = ContentAlignment.MiddleLeft;
            ConfirmUpdateBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            ConfirmUpdateBtn.UseVisualStyleBackColor = false;
            ConfirmUpdateBtn.Visible = false;
            ConfirmUpdateBtn.Click += ConfirmUpdateBtn_Click;
            // 
            // FirstNameTb
            // 
            FirstNameTb.Anchor = AnchorStyles.None;
            FirstNameTb.BackColor = Color.FromArgb(244, 255, 82);
            FirstNameTb.Enabled = false;
            FirstNameTb.Location = new Point(499, 152);
            FirstNameTb.Name = "FirstNameTb";
            FirstNameTb.Size = new Size(125, 27);
            FirstNameTb.TabIndex = 20;
            FirstNameTb.Visible = false;
            // 
            // EmailTb
            // 
            EmailTb.Anchor = AnchorStyles.None;
            EmailTb.BackColor = Color.FromArgb(244, 255, 82);
            EmailTb.Enabled = false;
            EmailTb.Location = new Point(499, 89);
            EmailTb.Name = "EmailTb";
            EmailTb.Size = new Size(125, 27);
            EmailTb.TabIndex = 19;
            EmailTb.Visible = false;
            // 
            // UserNameTb
            // 
            UserNameTb.Anchor = AnchorStyles.None;
            UserNameTb.BackColor = Color.FromArgb(244, 255, 82);
            UserNameTb.Enabled = false;
            UserNameTb.Location = new Point(499, 25);
            UserNameTb.Name = "UserNameTb";
            UserNameTb.Size = new Size(125, 27);
            UserNameTb.TabIndex = 18;
            UserNameTb.Visible = false;
            // 
            // DescriptionTb
            // 
            DescriptionTb.Anchor = AnchorStyles.None;
            DescriptionTb.BackColor = Color.FromArgb(244, 255, 82);
            DescriptionTb.Enabled = false;
            DescriptionTb.Location = new Point(499, 274);
            DescriptionTb.Multiline = true;
            DescriptionTb.Name = "DescriptionTb";
            DescriptionTb.Size = new Size(155, 62);
            DescriptionTb.TabIndex = 17;
            DescriptionTb.Visible = false;
            // 
            // UpdateUserBtn
            // 
            UpdateUserBtn.Anchor = AnchorStyles.None;
            UpdateUserBtn.BackColor = Color.FromArgb(244, 255, 82);
            UpdateUserBtn.FlatAppearance.BorderSize = 0;
            UpdateUserBtn.FlatStyle = FlatStyle.Flat;
            UpdateUserBtn.IconChar = FontAwesome.Sharp.IconChar.Edit;
            UpdateUserBtn.IconColor = Color.Black;
            UpdateUserBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            UpdateUserBtn.IconSize = 30;
            UpdateUserBtn.ImageAlign = ContentAlignment.MiddleRight;
            UpdateUserBtn.Location = new Point(17, 379);
            UpdateUserBtn.Name = "UpdateUserBtn";
            UpdateUserBtn.Size = new Size(102, 36);
            UpdateUserBtn.TabIndex = 16;
            UpdateUserBtn.Text = "Update";
            UpdateUserBtn.TextAlign = ContentAlignment.MiddleLeft;
            UpdateUserBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            UpdateUserBtn.UseVisualStyleBackColor = false;
            UpdateUserBtn.Click += UpdateUserBtn_Click;
            // 
            // DeleteUserBtn
            // 
            DeleteUserBtn.Anchor = AnchorStyles.None;
            DeleteUserBtn.BackColor = Color.FromArgb(244, 255, 82);
            DeleteUserBtn.FlatAppearance.BorderSize = 0;
            DeleteUserBtn.FlatStyle = FlatStyle.Flat;
            DeleteUserBtn.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            DeleteUserBtn.IconColor = Color.Black;
            DeleteUserBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            DeleteUserBtn.IconSize = 30;
            DeleteUserBtn.ImageAlign = ContentAlignment.MiddleRight;
            DeleteUserBtn.Location = new Point(177, 379);
            DeleteUserBtn.Name = "DeleteUserBtn";
            DeleteUserBtn.Size = new Size(94, 36);
            DeleteUserBtn.TabIndex = 15;
            DeleteUserBtn.Text = "Delete";
            DeleteUserBtn.TextAlign = ContentAlignment.MiddleLeft;
            DeleteUserBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            DeleteUserBtn.UseVisualStyleBackColor = false;
            DeleteUserBtn.Click += DeleteUserBtn_Click;
            // 
            // CheckReviewsBtn
            // 
            CheckReviewsBtn.Anchor = AnchorStyles.None;
            CheckReviewsBtn.BackColor = Color.FromArgb(244, 255, 82);
            CheckReviewsBtn.FlatAppearance.BorderSize = 0;
            CheckReviewsBtn.FlatStyle = FlatStyle.Flat;
            CheckReviewsBtn.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassDollar;
            CheckReviewsBtn.IconColor = Color.Black;
            CheckReviewsBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            CheckReviewsBtn.IconSize = 30;
            CheckReviewsBtn.ImageAlign = ContentAlignment.MiddleRight;
            CheckReviewsBtn.Location = new Point(326, 379);
            CheckReviewsBtn.Name = "CheckReviewsBtn";
            CheckReviewsBtn.Size = new Size(143, 36);
            CheckReviewsBtn.TabIndex = 14;
            CheckReviewsBtn.Text = "Check reviews";
            CheckReviewsBtn.TextAlign = ContentAlignment.MiddleLeft;
            CheckReviewsBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            CheckReviewsBtn.UseVisualStyleBackColor = false;
            CheckReviewsBtn.Visible = false;
            // 
            // UserLb
            // 
            UserLb.Anchor = AnchorStyles.None;
            UserLb.BackColor = Color.FromArgb(244, 255, 82);
            UserLb.FormattingEnabled = true;
            UserLb.Location = new Point(17, 3);
            UserLb.Name = "UserLb";
            UserLb.Size = new Size(452, 364);
            UserLb.TabIndex = 13;
            UserLb.SelectedIndexChanged += UserLb_SelectedIndexChanged;
            // 
            // ManageUsersPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(119, 45, 139);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "ManageUsersPage";
            Text = "MangeUsersPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox LastNameTb;
        private FontAwesome.Sharp.IconButton ConfirmUpdateBtn;
        private TextBox FirstNameTb;
        private TextBox EmailTb;
        private TextBox UserNameTb;
        private TextBox DescriptionTb;
        private FontAwesome.Sharp.IconButton UpdateUserBtn;
        private FontAwesome.Sharp.IconButton DeleteUserBtn;
        private FontAwesome.Sharp.IconButton CheckReviewsBtn;
        private ListBox UserLb;
    }
}