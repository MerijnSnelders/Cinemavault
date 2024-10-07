namespace PresentationLayer
{
	partial class ContentPage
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
            ContentLb = new ListBox();
            AddContentBtn = new FontAwesome.Sharp.IconButton();
            DeleteContentBtn = new FontAwesome.Sharp.IconButton();
            UpdateContentBtn = new FontAwesome.Sharp.IconButton();
            DescriptionTb = new TextBox();
            TitleTb = new TextBox();
            GenreTb = new TextBox();
            DateTimeTb = new TextBox();
            ConfirmUpdateBtn = new FontAwesome.Sharp.IconButton();
            DirectorTb = new TextBox();
            EpisodesNUD = new NumericUpDown();
            SeasonsNUD = new NumericUpDown();
            DurationTb = new TextBox();
            ((System.ComponentModel.ISupportInitialize)EpisodesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SeasonsNUD).BeginInit();
            SuspendLayout();
            // 
            // ContentLb
            // 
            ContentLb.Anchor = AnchorStyles.None;
            ContentLb.BackColor = Color.FromArgb(244, 255, 82);
            ContentLb.FormattingEnabled = true;
            ContentLb.Location = new Point(12, 12);
            ContentLb.Name = "ContentLb";
            ContentLb.Size = new Size(452, 364);
            ContentLb.TabIndex = 0;
            ContentLb.SelectedIndexChanged += ContentLb_SelectedIndexChanged;
            // 
            // AddContentBtn
            // 
            AddContentBtn.Anchor = AnchorStyles.None;
            AddContentBtn.BackColor = Color.FromArgb(244, 255, 82);
            AddContentBtn.FlatAppearance.BorderSize = 0;
            AddContentBtn.FlatStyle = FlatStyle.Flat;
            AddContentBtn.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            AddContentBtn.IconColor = Color.Black;
            AddContentBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddContentBtn.IconSize = 30;
            AddContentBtn.ImageAlign = ContentAlignment.MiddleRight;
            AddContentBtn.Location = new Point(38, 388);
            AddContentBtn.Name = "AddContentBtn";
            AddContentBtn.Size = new Size(135, 36);
            AddContentBtn.TabIndex = 1;
            AddContentBtn.Text = "Add content";
            AddContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            AddContentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            AddContentBtn.UseVisualStyleBackColor = false;
            AddContentBtn.Click += AddContentBtn_Click;
            // 
            // DeleteContentBtn
            // 
            DeleteContentBtn.Anchor = AnchorStyles.None;
            DeleteContentBtn.BackColor = Color.FromArgb(244, 255, 82);
            DeleteContentBtn.FlatAppearance.BorderSize = 0;
            DeleteContentBtn.FlatStyle = FlatStyle.Flat;
            DeleteContentBtn.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            DeleteContentBtn.IconColor = Color.Black;
            DeleteContentBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            DeleteContentBtn.IconSize = 30;
            DeleteContentBtn.ImageAlign = ContentAlignment.MiddleRight;
            DeleteContentBtn.Location = new Point(350, 388);
            DeleteContentBtn.Name = "DeleteContentBtn";
            DeleteContentBtn.Size = new Size(94, 36);
            DeleteContentBtn.TabIndex = 2;
            DeleteContentBtn.Text = "Delete";
            DeleteContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            DeleteContentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            DeleteContentBtn.UseVisualStyleBackColor = false;
            DeleteContentBtn.Click += DeleteContentBtn_Click;
            // 
            // UpdateContentBtn
            // 
            UpdateContentBtn.Anchor = AnchorStyles.None;
            UpdateContentBtn.BackColor = Color.FromArgb(244, 255, 82);
            UpdateContentBtn.FlatAppearance.BorderSize = 0;
            UpdateContentBtn.FlatStyle = FlatStyle.Flat;
            UpdateContentBtn.IconChar = FontAwesome.Sharp.IconChar.Edit;
            UpdateContentBtn.IconColor = Color.Black;
            UpdateContentBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            UpdateContentBtn.IconSize = 30;
            UpdateContentBtn.ImageAlign = ContentAlignment.MiddleRight;
            UpdateContentBtn.Location = new Point(211, 388);
            UpdateContentBtn.Name = "UpdateContentBtn";
            UpdateContentBtn.Size = new Size(102, 36);
            UpdateContentBtn.TabIndex = 3;
            UpdateContentBtn.Text = "Update";
            UpdateContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            UpdateContentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            UpdateContentBtn.UseVisualStyleBackColor = false;
            UpdateContentBtn.Click += UpdateContentBtn_Click;
            // 
            // DescriptionTb
            // 
            DescriptionTb.Anchor = AnchorStyles.None;
            DescriptionTb.BackColor = Color.FromArgb(244, 255, 82);
            DescriptionTb.Enabled = false;
            DescriptionTb.Location = new Point(494, 97);
            DescriptionTb.Multiline = true;
            DescriptionTb.Name = "DescriptionTb";
            DescriptionTb.Size = new Size(155, 62);
            DescriptionTb.TabIndex = 4;
            DescriptionTb.Visible = false;
            // 
            // TitleTb
            // 
            TitleTb.Anchor = AnchorStyles.None;
            TitleTb.BackColor = Color.FromArgb(244, 255, 82);
            TitleTb.Enabled = false;
            TitleTb.Location = new Point(494, 34);
            TitleTb.Name = "TitleTb";
            TitleTb.Size = new Size(125, 27);
            TitleTb.TabIndex = 5;
            TitleTb.Visible = false;
            // 
            // GenreTb
            // 
            GenreTb.Anchor = AnchorStyles.None;
            GenreTb.BackColor = Color.FromArgb(244, 255, 82);
            GenreTb.Enabled = false;
            GenreTb.Location = new Point(494, 194);
            GenreTb.Name = "GenreTb";
            GenreTb.Size = new Size(125, 27);
            GenreTb.TabIndex = 6;
            GenreTb.Visible = false;
            // 
            // DateTimeTb
            // 
            DateTimeTb.Anchor = AnchorStyles.None;
            DateTimeTb.BackColor = Color.FromArgb(244, 255, 82);
            DateTimeTb.Enabled = false;
            DateTimeTb.Location = new Point(494, 258);
            DateTimeTb.Name = "DateTimeTb";
            DateTimeTb.Size = new Size(125, 27);
            DateTimeTb.TabIndex = 7;
            DateTimeTb.Visible = false;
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
            ConfirmUpdateBtn.Location = new Point(494, 388);
            ConfirmUpdateBtn.Name = "ConfirmUpdateBtn";
            ConfirmUpdateBtn.Size = new Size(102, 36);
            ConfirmUpdateBtn.TabIndex = 8;
            ConfirmUpdateBtn.Text = "Confirm";
            ConfirmUpdateBtn.TextAlign = ContentAlignment.MiddleLeft;
            ConfirmUpdateBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            ConfirmUpdateBtn.UseVisualStyleBackColor = false;
            ConfirmUpdateBtn.Visible = false;
            ConfirmUpdateBtn.Click += ConfirmUpdateBtn_Click;
            // 
            // DirectorTb
            // 
            DirectorTb.Anchor = AnchorStyles.None;
            DirectorTb.BackColor = Color.FromArgb(244, 255, 82);
            DirectorTb.Enabled = false;
            DirectorTb.Location = new Point(494, 306);
            DirectorTb.Name = "DirectorTb";
            DirectorTb.Size = new Size(125, 27);
            DirectorTb.TabIndex = 9;
            DirectorTb.Visible = false;
            // 
            // EpisodesNUD
            // 
            EpisodesNUD.Anchor = AnchorStyles.None;
            EpisodesNUD.BackColor = Color.FromArgb(244, 255, 82);
            EpisodesNUD.Enabled = false;
            EpisodesNUD.Location = new Point(494, 349);
            EpisodesNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            EpisodesNUD.Name = "EpisodesNUD";
            EpisodesNUD.Size = new Size(150, 27);
            EpisodesNUD.TabIndex = 10;
            EpisodesNUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            EpisodesNUD.Visible = false;
            // 
            // SeasonsNUD
            // 
            SeasonsNUD.Anchor = AnchorStyles.None;
            SeasonsNUD.BackColor = Color.FromArgb(244, 255, 82);
            SeasonsNUD.Enabled = false;
            SeasonsNUD.Location = new Point(494, 306);
            SeasonsNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            SeasonsNUD.Name = "SeasonsNUD";
            SeasonsNUD.Size = new Size(150, 27);
            SeasonsNUD.TabIndex = 11;
            SeasonsNUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            SeasonsNUD.Visible = false;
            // 
            // DurationTb
            // 
            DurationTb.Anchor = AnchorStyles.None;
            DurationTb.BackColor = Color.FromArgb(244, 255, 82);
            DurationTb.Enabled = false;
            DurationTb.Location = new Point(494, 349);
            DurationTb.Name = "DurationTb";
            DurationTb.Size = new Size(125, 27);
            DurationTb.TabIndex = 12;
            DurationTb.Visible = false;
            // 
            // ContentPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(119, 45, 139);
            ClientSize = new Size(800, 450);
            Controls.Add(DurationTb);
            Controls.Add(SeasonsNUD);
            Controls.Add(EpisodesNUD);
            Controls.Add(DirectorTb);
            Controls.Add(ConfirmUpdateBtn);
            Controls.Add(DateTimeTb);
            Controls.Add(GenreTb);
            Controls.Add(TitleTb);
            Controls.Add(DescriptionTb);
            Controls.Add(UpdateContentBtn);
            Controls.Add(DeleteContentBtn);
            Controls.Add(AddContentBtn);
            Controls.Add(ContentLb);
            Name = "ContentPage";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)EpisodesNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)SeasonsNUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ContentLb;
		private FontAwesome.Sharp.IconButton AddContentBtn;
		private FontAwesome.Sharp.IconButton DeleteContentBtn;
		private FontAwesome.Sharp.IconButton UpdateContentBtn;
		private TextBox DescriptionTb;
		private TextBox TitleTb;
		private TextBox GenreTb;
		private TextBox DateTimeTb;
		private FontAwesome.Sharp.IconButton ConfirmUpdateBtn;
        private TextBox DirectorTb;
        private NumericUpDown EpisodesNUD;
        private NumericUpDown SeasonsNUD;
        private TextBox DurationTb;
    }
}