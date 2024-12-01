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
    public partial class ContentPage : Form
    {
        private HomePage homePage;
        private ContentManager contentManager;
        private List<Content> contents;
        public ContentPage(HomePage home, ContentManager contentManager)
        {
            InitializeComponent();
            homePage = home;
            this.contentManager = contentManager;
            contents = new List<Content>();
            foreach (Content content in contentManager.GetAllContent())
            {
                contents.Add(content);
                ContentLb.Items.Add(content.Title);
            }
        }

        private void AddContentBtn_Click(object sender, EventArgs e)
        {
            homePage.OpenChildForm(new AddContentPage(contentManager));
        }

        private void UpdateContentBtn_Click(object sender, EventArgs e)
        {
            if (ContentLb.SelectedItem != null)
            {
                EnableContent();
            }

        }

        private void ContentLb_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisableContent();
            if (ContentLb.SelectedItem != null)
            {
                ShowContent(contents[ContentLb.SelectedIndex]);
            }

        }
        private void ShowContent(Content content)
        {
            TitleTb.Text = content.Title;
            TitleTb.Visible = true;
            DescriptionTb.Text = content.Description;
            DescriptionTb.Visible = true;
            GenreTb.Text = content.Genre;
            GenreTb.Visible = true;
            DateTimeTb.Text = content.ReleaseDate.ToString();
            DateTimeTb.Visible = true;
            try
            {
                Movie movie = (Movie)content;
                DirectorTb.Text = movie.Director;
                DirectorTb.Visible = true;
                DurationTb.Text = movie.Duration.ToString();
                DurationTb.Visible = true;
                EpisodesNUD.Visible = false;
                SeasonsNUD.Visible = false;
            }
            catch (InvalidCastException)
            {
                Serie serie = (Serie)content;
                SeasonsNUD.Value = serie.Seasons;
                SeasonsNUD.Visible = true;
                EpisodesNUD.Value = serie.Episodes;
                EpisodesNUD.Visible = true;
                DurationTb.Visible = false;
                DirectorTb.Visible = false;
            }
        }
        private void EnableContent()
        {
            TitleTb.Enabled = true;
            DescriptionTb.Enabled = true;
            GenreTb.Enabled = true;
            DateTimeTb.Enabled = true;
            DurationTb.Enabled = true;
            EpisodesNUD.Enabled = true;
            SeasonsNUD.Enabled = true;
            DirectorTb.Enabled = true;
            ConfirmUpdateBtn.Visible = true;
        }
        private void DisableContent()
        {
            TitleTb.Enabled = false;
            DescriptionTb.Enabled = false;
            GenreTb.Enabled = false;
            DateTimeTb.Enabled = false;
            DurationTb.Enabled = false;
            EpisodesNUD.Enabled = false;
            SeasonsNUD.Enabled = false;
            DirectorTb.Enabled = false;
            ConfirmUpdateBtn.Visible = false;
        }
        private void ConfirmUpdateBtn_Click(object sender, EventArgs e)
        {
            // add movie/serie update
            if (ValidationCheck())
            {
                if (DirectorTb.Visible)
                {
                    if (contentManager.ContentCheck(TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), true, DirectorTb.Text, TimeSpan.Parse(DurationTb.Text), 0, 0))
                    {
                        contentManager.UpdateContent(contents[ContentLb.SelectedIndex].ContentId, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), true, DirectorTb.Text, TimeSpan.Parse(DurationTb.Text), 0, 0);
                    }
                    else
                    {
                        MessageBox.Show("invaled values");
                        return;
                    }

                }
                else
                {
                    if (contentManager.ContentCheck(TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), false, string.Empty, TimeSpan.Zero, (int)EpisodesNUD.Value, (int)SeasonsNUD.Value))
                    {
                        contentManager.UpdateContent(contents[ContentLb.SelectedIndex].ContentId, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), false, string.Empty, TimeSpan.Zero, (int)EpisodesNUD.Value, (int)SeasonsNUD.Value);
                    }
                    else
                    {
                        MessageBox.Show("invaled values");
                        return;
                    }
                }

                homePage.OpenChildForm(new ContentPage(homePage, contentManager));
            }
        }

        private bool ValidationCheck()
        {
            string empty = "";
            if (TitleTb.Text == empty || DescriptionTb.Text == empty || GenreTb.Text == empty || DateTimeTb.Text == empty)
            {
                MessageBox.Show("Please enter data into the boxes");
                return false;
            }
            if (DirectorTb.Visible)
            {
                if (DirectorTb.Text == empty || DurationTb.Text == empty)
                {
                    MessageBox.Show("Please enter data into the boxes");
                    return false;
                }
                try
                {
                    TimeSpan test = TimeSpan.Parse(DurationTb.Text);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please make sure the duration is hours:minutes:seconds");
                    return false;
                }
                catch(OverflowException)
                {
                    MessageBox.Show("To big duration");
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

        private void DeleteContentBtn_Click(object sender, EventArgs e)
        {
            if (ContentLb.SelectedItem != null)
            {
                if (!contentManager.RemoveContent(contents[ContentLb.SelectedIndex]))
                {
                    MessageBox.Show("Error deleting content");
                }
                homePage.OpenChildForm(new ContentPage(homePage, contentManager));
            }
        }
    }
}
