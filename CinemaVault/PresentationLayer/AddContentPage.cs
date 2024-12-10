using DataLayer.Entitys;
using LogicLayer;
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
        private ContentManager contentManager;
        public AddContentPage(ContentManager contentManager)
        {
            InitializeComponent();
            this.contentManager = contentManager;
        }
        private void MovieRb_CheckedChanged(object sender, EventArgs e)
        {
            if (MovieRb.Checked)
            {
                loadMovie();
            }
        }
        private void SerieRb_CheckedChanged(object sender, EventArgs e)
        {
            if(!MovieRb.Checked)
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

        private void AddContentBtn_Click(object sender, EventArgs e)
        {
            if (!validationCheck())
            {
                return;
            }

            Content content;
            if (MovieRb.Checked)
            {
                try
                {
                    contentManager.ContentCheck(TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), true, DirectorTb.Text, TimeSpan.Parse(DurationTb.Text), 0, 0);
                    content = new Movie(0, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), DirectorTb.Text, TimeSpan.Parse(DurationTb.Text));
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
                
            }
            else
            {
                try
                {
                    contentManager.ContentCheck(TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), false, DirectorTb.Text, TimeSpan.Zero, (int)SeasonsNUD.Value, (int)EpisodesNUD.Value);
                    content = new Serie(0, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), (int)SeasonsNUD.Value, (int)EpisodesNUD.Value);
                }
                catch(Exception ex)                   
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }
            try
            {
                contentManager.AddContent(content);
                MessageBox.Show("Content created");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ClearPage();
            
        }

        private bool validationCheck()
        {
            string empty = "";
            if (MovieRb.Checked != true && SerieRb.Checked != true)
            {
                MessageBox.Show("Please select what type of content this is");
                return false;
            }
            if (TitleTb.Text == empty || DescriptionTb.Text == empty || GenreTb.Text == empty || DateTimeTb.Text == empty)
            {
                MessageBox.Show("Please enter data into the boxes");
                return false;
            }
            if (MovieRb.Checked)
            {
                if (DirectorTb.Text == empty || DurationTb.Text == empty)
                {
                    MessageBox.Show("Please enter data into the boxes");
                    return false;
                }
                try
                {
                    TimeSpan test = TimeSpan.Parse(DurationTb.Text); // outof range error
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please make sure the duration is hours:minutes:seconds");
                    return false;
                }
            }
            try
            {
                DateTime test = DateTime.Parse(DateTimeTb.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter the release date as the following day/month/year");
                return false;
            }
            return true;
        }
        private void ClearPage()
        {
            MovieRb.Checked = false;
            SerieRb.Checked = false;
            TitleTb.Text = string.Empty;
            DescriptionTb.Text = string.Empty;
            GenreTb.Text = string.Empty;
            DateTimeTb.Text = string.Empty;
            DirectorTb.Text = string.Empty;
            DurationTb.Text = string.Empty;
            EpisodesNUD.Value = 1;
            SeasonsNUD.Value = 1;
            DirectorTb.Visible = false;
            DurationTb.Visible = false;
            SeasonsNUD.Visible = false;
            EpisodesNUD.Visible = false;
        }
    }
}
