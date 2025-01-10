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
            SearchTb = new TextBox();
            SearchBtn = new FontAwesome.Sharp.IconButton();
            PreviousPageBtn = new FontAwesome.Sharp.IconButton();
            NextPageBtn = new FontAwesome.Sharp.IconButton();
            PageNumberLbl = new Label();
            ((System.ComponentModel.ISupportInitialize)EpisodesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SeasonsNUD).BeginInit();
            SuspendLayout();
            // 
            // ContentLb
            // 
            ContentLb.Anchor = AnchorStyles.None;
            ContentLb.BackColor = Color.FromArgb(244, 255, 82);
            ContentLb.FormattingEnabled = true;
            ContentLb.Location = new Point(120, 82);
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
            AddContentBtn.Location = new Point(146, 458);
            AddContentBtn.Name = "AddContentBtn";
            AddContentBtn.Size = new Size(135, 36);
            AddContentBtn.TabIndex = 1;
            AddContentBtn.Text = "Add content";
            AddContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            AddContentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            AddContentBtn.UseVisualStyleBackColor = false;
            AddContentBtn.Click += AddContentBtn_Click;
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
            UpdateContentBtn.Location = new Point(319, 458);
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
            DescriptionTb.Location = new Point(602, 167);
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
            TitleTb.Location = new Point(602, 104);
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
            GenreTb.Location = new Point(602, 264);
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
            DateTimeTb.Location = new Point(602, 328);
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
            ConfirmUpdateBtn.Location = new Point(602, 458);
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
            DirectorTb.Location = new Point(602, 376);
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
            EpisodesNUD.Location = new Point(602, 419);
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
            SeasonsNUD.Location = new Point(602, 376);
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
            DurationTb.Location = new Point(602, 419);
            DurationTb.Name = "DurationTb";
            DurationTb.Size = new Size(125, 27);
            DurationTb.TabIndex = 12;
            DurationTb.Visible = false;
            // 
            // SearchTb
            // 
            SearchTb.Anchor = AnchorStyles.None;
            SearchTb.BackColor = Color.FromArgb(244, 255, 82);
            SearchTb.Location = new Point(120, 34);
            SearchTb.Name = "SearchTb";
            SearchTb.Size = new Size(272, 27);
            SearchTb.TabIndex = 14;
            // 
            // SearchBtn
            // 
            SearchBtn.Anchor = AnchorStyles.None;
            SearchBtn.BackColor = Color.FromArgb(244, 255, 82);
            SearchBtn.FlatAppearance.BorderSize = 0;
            SearchBtn.FlatStyle = FlatStyle.Flat;
            SearchBtn.IconChar = FontAwesome.Sharp.IconChar.Glasses;
            SearchBtn.IconColor = Color.Black;
            SearchBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SearchBtn.IconSize = 30;
            SearchBtn.ImageAlign = ContentAlignment.MiddleRight;
            SearchBtn.Location = new Point(440, 29);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.Size = new Size(102, 36);
            SearchBtn.TabIndex = 15;
            SearchBtn.Text = "Search";
            SearchBtn.TextAlign = ContentAlignment.MiddleLeft;
            SearchBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            SearchBtn.UseVisualStyleBackColor = false;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // PreviousPageBtn
            // 
            PreviousPageBtn.Anchor = AnchorStyles.None;
            PreviousPageBtn.BackColor = Color.FromArgb(244, 255, 82);
            PreviousPageBtn.FlatAppearance.BorderSize = 0;
            PreviousPageBtn.FlatStyle = FlatStyle.Flat;
            PreviousPageBtn.IconChar = FontAwesome.Sharp.IconChar.ArrowCircleLeft;
            PreviousPageBtn.IconColor = Color.Black;
            PreviousPageBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            PreviousPageBtn.IconSize = 30;
            PreviousPageBtn.ImageAlign = ContentAlignment.MiddleLeft;
            PreviousPageBtn.Location = new Point(120, 512);
            PreviousPageBtn.Name = "PreviousPageBtn";
            PreviousPageBtn.Size = new Size(163, 36);
            PreviousPageBtn.TabIndex = 16;
            PreviousPageBtn.Text = "Previous page";
            PreviousPageBtn.TextAlign = ContentAlignment.MiddleRight;
            PreviousPageBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            PreviousPageBtn.UseVisualStyleBackColor = false;
            PreviousPageBtn.Click += PreviousPageBtn_Click;
            // 
            // NextPageBtn
            // 
            NextPageBtn.Anchor = AnchorStyles.None;
            NextPageBtn.BackColor = Color.FromArgb(244, 255, 82);
            NextPageBtn.FlatAppearance.BorderSize = 0;
            NextPageBtn.FlatStyle = FlatStyle.Flat;
            NextPageBtn.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            NextPageBtn.IconColor = Color.Black;
            NextPageBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            NextPageBtn.IconSize = 30;
            NextPageBtn.ImageAlign = ContentAlignment.MiddleRight;
            NextPageBtn.Location = new Point(440, 512);
            NextPageBtn.Name = "NextPageBtn";
            NextPageBtn.Size = new Size(132, 36);
            NextPageBtn.TabIndex = 17;
            NextPageBtn.Text = "Next page";
            NextPageBtn.TextAlign = ContentAlignment.MiddleLeft;
            NextPageBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            NextPageBtn.UseVisualStyleBackColor = false;
            NextPageBtn.Click += NextPageBtn_Click;
            // 
            // PageNumberLbl
            // 
            PageNumberLbl.Anchor = AnchorStyles.None;
            PageNumberLbl.AutoSize = true;
            PageNumberLbl.ForeColor = Color.White;
            PageNumberLbl.Location = new Point(353, 520);
            PageNumberLbl.Name = "PageNumberLbl";
            PageNumberLbl.Size = new Size(0, 20);
            PageNumberLbl.TabIndex = 18;
            // 
            // ContentPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(119, 45, 139);
            ClientSize = new Size(1016, 590);
            Controls.Add(PageNumberLbl);
            Controls.Add(NextPageBtn);
            Controls.Add(PreviousPageBtn);
            Controls.Add(SearchBtn);
            Controls.Add(SearchTb);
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
        private TextBox SearchTb;
        private FontAwesome.Sharp.IconButton SearchBtn;
        private FontAwesome.Sharp.IconButton PreviousPageBtn;
        private FontAwesome.Sharp.IconButton NextPageBtn;
        private Label PageNumberLbl;
    }
}