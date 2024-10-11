using DataLayer;
using FontAwesome.Sharp;
using LogicLayer;
using System.Runtime.InteropServices;

namespace PresentationLayer
{
	public partial class HomePage : Form
	{
		private IconButton currentBtn;
		private Panel MidTopPanel;
		private Color color = Color.FromArgb(119, 45, 139);
		private Form currentChildForm;
		private ContentManager contentManager;
		private UserManager userManager;
		public HomePage()
		{
			InitializeComponent();
			MidTopPanel = new Panel();
			MidTopPanel.Size = new Size(7, 60);
			PanelMenu.Controls.Add(MidTopPanel);
			this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
			contentManager = new ContentManager(new ContentDbHelper(new MovieDbHelper(), new SerieDbHelper()));
			userManager = new UserManager(new UserDbHelper());
		}

		private void ActiveButton(object sender, Color color)
		{
			if (sender != null)
			{
				DeactivateButton();
				currentBtn = (IconButton)sender;
				currentBtn.BackColor = Color.FromArgb(244, 235, 24); //just testing
				currentBtn.TextAlign = ContentAlignment.MiddleCenter;
				currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
				currentBtn.ImageAlign = ContentAlignment.MiddleRight;
				currentBtn.ForeColor = color;
				currentBtn.IconColor = color;
				MidTopPanel.BackColor = color;
				MidTopPanel.Location = new Point(currentBtn.Location.X, currentBtn.Location.Y);
				MidTopPanel.Visible = true;
				MidTopPanel.BringToFront();
			}
		}

		private void DeactivateButton()
		{
			if (currentBtn != null)
			{
				currentBtn.BackColor = Color.FromArgb(244, 255, 82);
				currentBtn.ForeColor = Color.FromArgb(119, 45, 139);
				currentBtn.TextAlign = ContentAlignment.MiddleLeft;
				currentBtn.IconColor = Color.FromArgb(119, 45, 139);
				currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
				currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
				MidTopPanel.BackColor = Color.FromArgb(119, 45, 139);
			}
		}

		[DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
		private static extern void ReleaseCapture();
		[DllImport("user32.DLL", EntryPoint = "SendMessage")]
		private static extern void SendMesssage(System.IntPtr hWnd, int wMsg, int wParam, int IParam);

		private void topBar_MouseDown(object sender, MouseEventArgs e)
		{
			ReleaseCapture();
			SendMesssage(this.Handle, 0x112, 0xf012, 0);
		}

		public void OpenChildForm(Form childForm)
		{
			if (currentChildForm != null)
			{
				currentChildForm.Close();
			}
			currentChildForm = childForm;
			childForm.TopLevel = false;
			childForm.FormBorderStyle = FormBorderStyle.None;
			childForm.Dock = DockStyle.Fill;

			MainPanel.Controls.Add(childForm);
			MainPanel.Tag = childForm;

			childForm.Location = new Point(
				(MainPanel.Width - childForm.Width) / 2,
				(MainPanel.Height - childForm.Height) / 2);
			childForm.BringToFront();
			childForm.Show();
		}

		private void ContentBtn_Click(object sender, EventArgs e)
		{
			ActiveButton(sender, color);
			OpenChildForm(new ContentPage(this, contentManager));
		}

		private void AddContentBtn_Click(object sender, EventArgs e)
		{
			ActiveButton(sender, color);
			OpenChildForm(new AddContentPage(contentManager));
		}

		private void MinimizeBtn_Click(object sender, EventArgs e)
		{
			WindowState = FormWindowState.Minimized;
		}

		private void CloseBtn_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void MaximizeBtn_Click(object sender, EventArgs e)
		{
			if (WindowState == FormWindowState.Normal)
			{
				WindowState = FormWindowState.Maximized;
			}
			else
			{
				WindowState = FormWindowState.Normal;
			}
		}

		private void CloseBtn_MouseEnter(object sender, EventArgs e)
		{
			CloseBtn.BackColor = Color.Red;
		}

		private void CloseBtn_MouseLeave(object sender, EventArgs e)
		{
			CloseBtn.BackColor = Color.FromArgb(244, 255, 82);
		}

		private void MaximizeBtn_MouseEnter(object sender, EventArgs e)
		{
			MaximizeBtn.BackColor = Color.FromArgb(244, 235, 24);
		}

		private void MaximizeBtn_MouseLeave(object sender, EventArgs e)
		{
			MaximizeBtn.BackColor = Color.FromArgb(244, 255, 82);
		}

		private void MinimizeBtn_MouseEnter(object sender, EventArgs e)
		{
			MinimizeBtn.BackColor = Color.FromArgb(244, 235, 24);
		}

		private void MinimizeBtn_MouseLeave(object sender, EventArgs e)
		{
			MinimizeBtn.BackColor = Color.FromArgb(244, 255, 82);
		}

		private void StatisticBtn_Click(object sender, EventArgs e)
		{
			ActiveButton(sender, color);
			OpenChildForm(new ManageUsersPage(this, userManager));
		}
	}
}
