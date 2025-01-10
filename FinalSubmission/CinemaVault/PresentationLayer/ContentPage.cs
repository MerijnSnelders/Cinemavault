using DataLayer.Entitys;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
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
        private int currentPage = 1;
        private const int pageSize = 5;
        public ContentPage(HomePage home, ContentManager contentManager)
        {
            InitializeComponent();
            homePage = home;
            this.contentManager = contentManager;
            contents = new List<Content>();
            LoadContent();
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
                    try
                    {
                        contentManager.UpdateContent(contents[ContentLb.SelectedIndex].ContentId, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), true, DirectorTb.Text, TimeSpan.Parse(DurationTb.Text), 0, 0);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        contentManager.UpdateContent(contents[ContentLb.SelectedIndex].ContentId, TitleTb.Text, DescriptionTb.Text, GenreTb.Text, DateTime.Parse(DateTimeTb.Text), false, string.Empty, TimeSpan.Zero, (int)EpisodesNUD.Value, (int)SeasonsNUD.Value);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                catch (OverflowException)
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
                try
                {
                    contentManager.RemoveContent(contents[ContentLb.SelectedIndex]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                homePage.OpenChildForm(new ContentPage(homePage, contentManager));
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            LoadContent();
        }
        private void LoadContent()
        {
            string query = SearchTb.Text;
            Content[] contentArray = contentManager.SearchContent(query, currentPage, pageSize);

            ContentLb.Items.Clear();
            foreach (var content in contentArray)
            {
                ContentLb.Items.Add(content.Title);
            }

            PageNumberLbl.Text = $"Page: {currentPage}";

            PreviousPageBtn.Enabled = currentPage > 1;
            NextPageBtn.Enabled = contentArray.Length == pageSize;
        }

        private void NextPageBtn_Click(object sender, EventArgs e)
        {
            currentPage++;
            LoadContent();
        }

        private void PreviousPageBtn_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadContent();
            }
        }
    }
}
