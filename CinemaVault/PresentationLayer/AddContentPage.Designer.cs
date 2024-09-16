namespace PresentationLayer
{
	partial class AddContentPage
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
            EpisodesNUD = new NumericUpDown();
            SeasonsNUD = new NumericUpDown();
            EpisodesLb = new Label();
            SeasonLb = new Label();
            DurationLb = new Label();
            DirectorLb = new Label();
            DurationTb = new TextBox();
            DirectorTb = new TextBox();
            MovieRb = new RadioButton();
            SerieRb = new RadioButton();
            DescriptionLb = new Label();
            genreLb = new Label();
            ReleaseDateLb = new Label();
            TitleLb = new Label();
            DateTimeTb = new TextBox();
            GenreTb = new TextBox();
            DescriptionTb = new TextBox();
            TitleTb = new TextBox();
            AddContentBtn = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EpisodesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SeasonsNUD).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(EpisodesNUD);
            panel1.Controls.Add(SeasonsNUD);
            panel1.Controls.Add(EpisodesLb);
            panel1.Controls.Add(SeasonLb);
            panel1.Controls.Add(DurationLb);
            panel1.Controls.Add(DirectorLb);
            panel1.Controls.Add(DurationTb);
            panel1.Controls.Add(DirectorTb);
            panel1.Controls.Add(MovieRb);
            panel1.Controls.Add(SerieRb);
            panel1.Controls.Add(DescriptionLb);
            panel1.Controls.Add(genreLb);
            panel1.Controls.Add(ReleaseDateLb);
            panel1.Controls.Add(TitleLb);
            panel1.Controls.Add(DateTimeTb);
            panel1.Controls.Add(GenreTb);
            panel1.Controls.Add(DescriptionTb);
            panel1.Controls.Add(TitleTb);
            panel1.Controls.Add(AddContentBtn);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(749, 426);
            panel1.TabIndex = 5;
            // 
            // EpisodesNUD
            // 
            EpisodesNUD.BackColor = Color.FromArgb(244, 255, 82);
            EpisodesNUD.Location = new Point(523, 166);
            EpisodesNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            EpisodesNUD.Name = "EpisodesNUD";
            EpisodesNUD.Size = new Size(150, 27);
            EpisodesNUD.TabIndex = 25;
            EpisodesNUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            EpisodesNUD.Visible = false;
            // 
            // SeasonsNUD
            // 
            SeasonsNUD.BackColor = Color.FromArgb(244, 255, 82);
            SeasonsNUD.Location = new Point(523, 124);
            SeasonsNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            SeasonsNUD.Name = "SeasonsNUD";
            SeasonsNUD.Size = new Size(150, 27);
            SeasonsNUD.TabIndex = 24;
            SeasonsNUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            SeasonsNUD.Visible = false;
            // 
            // EpisodesLb
            // 
            EpisodesLb.AutoSize = true;
            EpisodesLb.Font = new Font("Segoe UI", 12F);
            EpisodesLb.ForeColor = Color.FromArgb(244, 255, 82);
            EpisodesLb.Location = new Point(409, 161);
            EpisodesLb.Name = "EpisodesLb";
            EpisodesLb.Size = new Size(93, 28);
            EpisodesLb.TabIndex = 23;
            EpisodesLb.Text = "Episodes:";
            EpisodesLb.Visible = false;
            // 
            // SeasonLb
            // 
            SeasonLb.AutoSize = true;
            SeasonLb.Font = new Font("Segoe UI", 12F);
            SeasonLb.ForeColor = Color.FromArgb(244, 255, 82);
            SeasonLb.Location = new Point(409, 119);
            SeasonLb.Name = "SeasonLb";
            SeasonLb.Size = new Size(78, 28);
            SeasonLb.TabIndex = 22;
            SeasonLb.Text = "Season:";
            SeasonLb.Visible = false;
            // 
            // DurationLb
            // 
            DurationLb.AutoSize = true;
            DurationLb.Font = new Font("Segoe UI", 12F);
            DurationLb.ForeColor = Color.FromArgb(244, 255, 82);
            DurationLb.Location = new Point(409, 161);
            DurationLb.Name = "DurationLb";
            DurationLb.Size = new Size(93, 28);
            DurationLb.TabIndex = 19;
            DurationLb.Text = "Duration:";
            DurationLb.Visible = false;
            // 
            // DirectorLb
            // 
            DirectorLb.AutoSize = true;
            DirectorLb.Font = new Font("Segoe UI", 12F);
            DirectorLb.ForeColor = Color.FromArgb(244, 255, 82);
            DirectorLb.Location = new Point(409, 119);
            DirectorLb.Name = "DirectorLb";
            DirectorLb.Size = new Size(87, 28);
            DirectorLb.TabIndex = 18;
            DirectorLb.Text = "Director:";
            DirectorLb.Visible = false;
            // 
            // DurationTb
            // 
            DurationTb.Anchor = AnchorStyles.None;
            DurationTb.BackColor = Color.FromArgb(244, 255, 82);
            DurationTb.Location = new Point(523, 165);
            DurationTb.Name = "DurationTb";
            DurationTb.Size = new Size(125, 27);
            DurationTb.TabIndex = 17;
            DurationTb.Visible = false;
            // 
            // DirectorTb
            // 
            DirectorTb.Anchor = AnchorStyles.None;
            DirectorTb.BackColor = Color.FromArgb(244, 255, 82);
            DirectorTb.Location = new Point(523, 123);
            DirectorTb.Name = "DirectorTb";
            DirectorTb.Size = new Size(125, 27);
            DirectorTb.TabIndex = 16;
            DirectorTb.Visible = false;
            // 
            // MovieRb
            // 
            MovieRb.AutoSize = true;
            MovieRb.Font = new Font("Segoe UI", 12F);
            MovieRb.ForeColor = Color.FromArgb(244, 255, 82);
            MovieRb.Location = new Point(234, 23);
            MovieRb.Name = "MovieRb";
            MovieRb.Size = new Size(88, 32);
            MovieRb.TabIndex = 15;
            MovieRb.TabStop = true;
            MovieRb.Text = "Movie";
            MovieRb.UseVisualStyleBackColor = true;
            MovieRb.CheckedChanged += MovieRb_CheckedChanged;
            // 
            // SerieRb
            // 
            SerieRb.AutoSize = true;
            SerieRb.Font = new Font("Segoe UI", 12F);
            SerieRb.ForeColor = Color.FromArgb(244, 255, 82);
            SerieRb.Location = new Point(359, 23);
            SerieRb.Name = "SerieRb";
            SerieRb.Size = new Size(76, 32);
            SerieRb.TabIndex = 14;
            SerieRb.TabStop = true;
            SerieRb.Text = "Serie";
            SerieRb.UseVisualStyleBackColor = true;
            SerieRb.CheckedChanged += SerieRb_CheckedChanged;
            // 
            // DescriptionLb
            // 
            DescriptionLb.AutoSize = true;
            DescriptionLb.Font = new Font("Segoe UI", 12F);
            DescriptionLb.ForeColor = Color.FromArgb(244, 255, 82);
            DescriptionLb.Location = new Point(105, 161);
            DescriptionLb.Name = "DescriptionLb";
            DescriptionLb.Size = new Size(116, 28);
            DescriptionLb.TabIndex = 13;
            DescriptionLb.Text = "Description:";
            // 
            // genreLb
            // 
            genreLb.AutoSize = true;
            genreLb.Font = new Font("Segoe UI", 12F);
            genreLb.ForeColor = Color.FromArgb(244, 255, 82);
            genreLb.Location = new Point(153, 247);
            genreLb.Name = "genreLb";
            genreLb.Size = new Size(68, 28);
            genreLb.TabIndex = 12;
            genreLb.Text = "Genre:";
            // 
            // ReleaseDateLb
            // 
            ReleaseDateLb.AutoSize = true;
            ReleaseDateLb.Font = new Font("Segoe UI", 12F);
            ReleaseDateLb.ForeColor = Color.FromArgb(244, 255, 82);
            ReleaseDateLb.Location = new Point(97, 294);
            ReleaseDateLb.Name = "ReleaseDateLb";
            ReleaseDateLb.Size = new Size(124, 28);
            ReleaseDateLb.TabIndex = 11;
            ReleaseDateLb.Text = "Release date:";
            // 
            // TitleLb
            // 
            TitleLb.AutoSize = true;
            TitleLb.Font = new Font("Segoe UI", 12F);
            TitleLb.ForeColor = Color.FromArgb(244, 255, 82);
            TitleLb.Location = new Point(168, 97);
            TitleLb.Name = "TitleLb";
            TitleLb.Size = new Size(53, 28);
            TitleLb.TabIndex = 10;
            TitleLb.Text = "Title:";
            // 
            // DateTimeTb
            // 
            DateTimeTb.Anchor = AnchorStyles.None;
            DateTimeTb.BackColor = Color.FromArgb(244, 255, 82);
            DateTimeTb.Location = new Point(234, 298);
            DateTimeTb.Name = "DateTimeTb";
            DateTimeTb.Size = new Size(125, 27);
            DateTimeTb.TabIndex = 9;
            // 
            // GenreTb
            // 
            GenreTb.Anchor = AnchorStyles.None;
            GenreTb.BackColor = Color.FromArgb(244, 255, 82);
            GenreTb.Location = new Point(234, 251);
            GenreTb.Name = "GenreTb";
            GenreTb.Size = new Size(125, 27);
            GenreTb.TabIndex = 8;
            // 
            // DescriptionTb
            // 
            DescriptionTb.Anchor = AnchorStyles.None;
            DescriptionTb.BackColor = Color.FromArgb(244, 255, 82);
            DescriptionTb.Location = new Point(234, 164);
            DescriptionTb.Multiline = true;
            DescriptionTb.Name = "DescriptionTb";
            DescriptionTb.Size = new Size(155, 62);
            DescriptionTb.TabIndex = 7;
            // 
            // TitleTb
            // 
            TitleTb.Anchor = AnchorStyles.None;
            TitleTb.BackColor = Color.FromArgb(244, 255, 82);
            TitleTb.Location = new Point(234, 101);
            TitleTb.Name = "TitleTb";
            TitleTb.Size = new Size(125, 27);
            TitleTb.TabIndex = 6;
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
            AddContentBtn.Location = new Point(434, 302);
            AddContentBtn.Name = "AddContentBtn";
            AddContentBtn.Size = new Size(135, 36);
            AddContentBtn.TabIndex = 5;
            AddContentBtn.Text = "Add content";
            AddContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            AddContentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            AddContentBtn.UseVisualStyleBackColor = false;
            AddContentBtn.Click += AddContentBtn_Click;
            // 
            // AddContentPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(119, 45, 139);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "AddContentPage";
            Text = "AddContentPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EpisodesNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)SeasonsNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private FontAwesome.Sharp.IconButton AddContentBtn;
        private TextBox TitleTb;
        private TextBox DescriptionTb;
        private TextBox GenreTb;
        private Label TitleLb;
        private TextBox DateTimeTb;
        private Label DescriptionLb;
        private Label genreLb;
        private Label ReleaseDateLb;
        private RadioButton MovieRb;
        private RadioButton SerieRb;
        private Label DurationLb;
        private Label DirectorLb;
        private TextBox DurationTb;
        private TextBox DirectorTb;
        private Label EpisodesLb;
        private Label SeasonLb;
        private NumericUpDown SeasonsNUD;
        private NumericUpDown EpisodesNUD;
    }
}