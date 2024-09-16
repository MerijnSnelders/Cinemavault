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
    public partial class AddContentPage : Form
    {
        public AddContentPage()
        {
            InitializeComponent();
        }
        private void MovieRb_CheckedChanged(object sender, EventArgs e)
        {
            if (MovieRb.Checked)
            {
                loadMovie();
            }
            else
            {
                loadSerie();
            }
        }

        private void loadMovie()
        {
            DirectorLb.Visible = true;
            DirectorTb.Visible = true;
            DurationLb.Visible = true;
            DurationTb.Visible = true;
            SeasonLb.Visible = false;
            SeasonsNUD.Visible = false;
            EpisodesLb.Visible = false;
            EpisodesNUD.Visible = false;
        }
        private void loadSerie()
        {
            DirectorLb.Visible = false;
            DirectorTb.Visible = false;
            DurationLb.Visible = false;
            DurationTb.Visible = false;
            SeasonLb.Visible = true;
            SeasonsNUD.Visible = true;
            EpisodesLb.Visible = true;
            EpisodesNUD.Visible = true;
        }
    }
}
