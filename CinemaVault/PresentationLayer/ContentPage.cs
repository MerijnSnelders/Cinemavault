using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class ContentPage : Form
    {
        HomePage homePage;
        public ContentPage(HomePage home)
        {
            InitializeComponent();
            homePage = home;
        }

        private void AddContentBtn_Click(object sender, EventArgs e)
        {
            homePage.OpenChildForm(new AddContentPage());
        }

    }
}
