namespace PresentationLayer
{
    partial class HomePage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            PanelMenu = new Panel();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            MangeUsersbtn = new FontAwesome.Sharp.IconButton();
            AddContentBtn = new FontAwesome.Sharp.IconButton();
            ContentBtn = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            TitleBar = new Panel();
            panel3 = new Panel();
            MaximizeBtn = new FontAwesome.Sharp.IconPictureBox();
            CloseBtn = new FontAwesome.Sharp.IconPictureBox();
            MinimizeBtn = new FontAwesome.Sharp.IconPictureBox();
            MainPanel = new Panel();
            panel2 = new Panel();
            PanelMenu.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            TitleBar.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MaximizeBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CloseBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MinimizeBtn).BeginInit();
            SuspendLayout();
            // 
            // PanelMenu
            // 
            PanelMenu.BackColor = Color.FromArgb(244, 255, 82);
            PanelMenu.Controls.Add(iconButton4);
            PanelMenu.Controls.Add(MangeUsersbtn);
            PanelMenu.Controls.Add(AddContentBtn);
            PanelMenu.Controls.Add(ContentBtn);
            PanelMenu.Controls.Add(panel1);
            PanelMenu.Dock = DockStyle.Left;
            PanelMenu.Location = new Point(0, 0);
            PanelMenu.Name = "PanelMenu";
            PanelMenu.Size = new Size(220, 496);
            PanelMenu.TabIndex = 0;
            // 
            // iconButton4
            // 
            iconButton4.BackColor = Color.FromArgb(244, 255, 82);
            iconButton4.Dock = DockStyle.Top;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.ForeColor = Color.FromArgb(119, 45, 139);
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.FileVideo;
            iconButton4.IconColor = Color.FromArgb(119, 45, 139);
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Location = new Point(0, 320);
            iconButton4.Name = "iconButton4";
            iconButton4.Padding = new Padding(5, 0, 20, 0);
            iconButton4.Size = new Size(220, 60);
            iconButton4.TabIndex = 4;
            iconButton4.Text = "iconButton4";
            iconButton4.TextAlign = ContentAlignment.MiddleLeft;
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = false;
            // 
            // MangeUsersbtn
            // 
            MangeUsersbtn.BackColor = Color.FromArgb(244, 255, 82);
            MangeUsersbtn.Dock = DockStyle.Top;
            MangeUsersbtn.FlatAppearance.BorderSize = 0;
            MangeUsersbtn.FlatStyle = FlatStyle.Flat;
            MangeUsersbtn.ForeColor = Color.FromArgb(119, 45, 139);
            MangeUsersbtn.IconChar = FontAwesome.Sharp.IconChar.UsersCog;
            MangeUsersbtn.IconColor = Color.FromArgb(119, 45, 139);
            MangeUsersbtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            MangeUsersbtn.ImageAlign = ContentAlignment.MiddleLeft;
            MangeUsersbtn.Location = new Point(0, 260);
            MangeUsersbtn.Name = "MangeUsersbtn";
            MangeUsersbtn.Padding = new Padding(5, 0, 20, 0);
            MangeUsersbtn.Size = new Size(220, 60);
            MangeUsersbtn.TabIndex = 3;
            MangeUsersbtn.Text = "Mange users";
            MangeUsersbtn.TextAlign = ContentAlignment.MiddleLeft;
            MangeUsersbtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            MangeUsersbtn.UseVisualStyleBackColor = false;
            MangeUsersbtn.Click += StatisticBtn_Click;
            // 
            // AddContentBtn
            // 
            AddContentBtn.BackColor = Color.FromArgb(244, 255, 82);
            AddContentBtn.Dock = DockStyle.Top;
            AddContentBtn.FlatAppearance.BorderSize = 0;
            AddContentBtn.FlatStyle = FlatStyle.Flat;
            AddContentBtn.ForeColor = Color.FromArgb(119, 45, 139);
            AddContentBtn.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            AddContentBtn.IconColor = Color.FromArgb(119, 45, 139);
            AddContentBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddContentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            AddContentBtn.Location = new Point(0, 200);
            AddContentBtn.Name = "AddContentBtn";
            AddContentBtn.Padding = new Padding(5, 0, 20, 0);
            AddContentBtn.Size = new Size(220, 60);
            AddContentBtn.TabIndex = 2;
            AddContentBtn.Text = "Add content";
            AddContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            AddContentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            AddContentBtn.UseVisualStyleBackColor = false;
            AddContentBtn.Click += AddContentBtn_Click;
            // 
            // ContentBtn
            // 
            ContentBtn.BackColor = Color.FromArgb(244, 255, 82);
            ContentBtn.Dock = DockStyle.Top;
            ContentBtn.FlatAppearance.BorderSize = 0;
            ContentBtn.FlatStyle = FlatStyle.Flat;
            ContentBtn.ForeColor = Color.FromArgb(119, 45, 139);
            ContentBtn.IconChar = FontAwesome.Sharp.IconChar.FileVideo;
            ContentBtn.IconColor = Color.FromArgb(119, 45, 139);
            ContentBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ContentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            ContentBtn.Location = new Point(0, 140);
            ContentBtn.Name = "ContentBtn";
            ContentBtn.Padding = new Padding(5, 0, 20, 0);
            ContentBtn.Size = new Size(220, 60);
            ContentBtn.TabIndex = 1;
            ContentBtn.Text = "Content";
            ContentBtn.TextAlign = ContentAlignment.MiddleLeft;
            ContentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            ContentBtn.UseVisualStyleBackColor = false;
            ContentBtn.Click += ContentBtn_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 140);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(52, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(137, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // TitleBar
            // 
            TitleBar.BackColor = Color.FromArgb(244, 255, 82);
            TitleBar.Controls.Add(panel3);
            TitleBar.Dock = DockStyle.Top;
            TitleBar.Location = new Point(220, 0);
            TitleBar.Name = "TitleBar";
            TitleBar.Size = new Size(893, 75);
            TitleBar.TabIndex = 1;
            TitleBar.MouseDown += topBar_MouseDown;
            // 
            // panel3
            // 
            panel3.Controls.Add(MaximizeBtn);
            panel3.Controls.Add(CloseBtn);
            panel3.Controls.Add(MinimizeBtn);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(698, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 75);
            panel3.TabIndex = 3;
            // 
            // MaximizeBtn
            // 
            MaximizeBtn.BackColor = Color.FromArgb(244, 255, 82);
            MaximizeBtn.ForeColor = Color.FromArgb(119, 45, 139);
            MaximizeBtn.IconChar = FontAwesome.Sharp.IconChar.Expand;
            MaximizeBtn.IconColor = Color.FromArgb(119, 45, 139);
            MaximizeBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            MaximizeBtn.IconSize = 36;
            MaximizeBtn.Location = new Point(108, 3);
            MaximizeBtn.Name = "MaximizeBtn";
            MaximizeBtn.Size = new Size(36, 36);
            MaximizeBtn.TabIndex = 0;
            MaximizeBtn.TabStop = false;
            MaximizeBtn.Click += MaximizeBtn_Click;
            MaximizeBtn.MouseEnter += MaximizeBtn_MouseEnter;
            MaximizeBtn.MouseLeave += MaximizeBtn_MouseLeave;
            // 
            // CloseBtn
            // 
            CloseBtn.BackColor = Color.FromArgb(244, 255, 82);
            CloseBtn.ForeColor = Color.FromArgb(119, 45, 139);
            CloseBtn.IconChar = FontAwesome.Sharp.IconChar.X;
            CloseBtn.IconColor = Color.FromArgb(119, 45, 139);
            CloseBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            CloseBtn.IconSize = 36;
            CloseBtn.Location = new Point(154, 3);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(36, 36);
            CloseBtn.TabIndex = 2;
            CloseBtn.TabStop = false;
            CloseBtn.Click += CloseBtn_Click;
            CloseBtn.MouseEnter += CloseBtn_MouseEnter;
            CloseBtn.MouseLeave += CloseBtn_MouseLeave;
            // 
            // MinimizeBtn
            // 
            MinimizeBtn.BackColor = Color.FromArgb(244, 255, 82);
            MinimizeBtn.ForeColor = Color.FromArgb(119, 45, 139);
            MinimizeBtn.IconChar = FontAwesome.Sharp.IconChar.Subtract;
            MinimizeBtn.IconColor = Color.FromArgb(119, 45, 139);
            MinimizeBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            MinimizeBtn.IconSize = 36;
            MinimizeBtn.Location = new Point(66, 3);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(36, 36);
            MinimizeBtn.TabIndex = 1;
            MinimizeBtn.TabStop = false;
            MinimizeBtn.Click += MinimizeBtn_Click;
            MinimizeBtn.MouseEnter += MinimizeBtn_MouseEnter;
            MinimizeBtn.MouseLeave += MinimizeBtn_MouseLeave;
            // 
            // MainPanel
            // 
            MainPanel.BackColor = Color.FromArgb(119, 45, 139);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(220, 75);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(893, 421);
            MainPanel.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(244, 255, 82);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(220, 466);
            panel2.Name = "panel2";
            panel2.Size = new Size(893, 30);
            panel2.TabIndex = 3;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1113, 496);
            Controls.Add(panel2);
            Controls.Add(MainPanel);
            Controls.Add(TitleBar);
            Controls.Add(PanelMenu);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HomePage";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            PanelMenu.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            TitleBar.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MaximizeBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)CloseBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)MinimizeBtn).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelMenu;
		private FontAwesome.Sharp.IconButton ContentBtn;
		private Panel panel1;
		private PictureBox pictureBox1;
		private FontAwesome.Sharp.IconButton iconButton4;
		private FontAwesome.Sharp.IconButton MangeUsersbtn;
		private FontAwesome.Sharp.IconButton AddContentBtn;
		private Panel TitleBar;
		private Panel MainPanel;
		private Panel panel2;
		private FontAwesome.Sharp.IconPictureBox CloseBtn;
		private FontAwesome.Sharp.IconPictureBox MinimizeBtn;
		private FontAwesome.Sharp.IconPictureBox MaximizeBtn;
		private Panel panel3;
    }
}
