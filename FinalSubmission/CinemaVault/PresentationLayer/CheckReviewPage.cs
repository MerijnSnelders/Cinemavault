using DataLayer;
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
    public partial class CheckReviewPage : Form
    {
        private ReviewManager reviewManager;
        private Review[] reviews;
        private HomePage homePage;
        private User user;
        public CheckReviewPage(User user, HomePage home)
        {
            InitializeComponent();
            this.user = user;
            this.homePage = home;
            reviewManager = new ReviewManager(new ReviewDbHelper(new UserDbHelper()));
            reviews = reviewManager.GetReviewsByUserId(user.Id);
            foreach (Review review in reviews)
            {
                ReviewLb.Items.Add(review.Comment);
            }
            UserNameLb.Text = user.Username;
        }

        private void DeleteReviewBtn_Click(object sender, EventArgs e)
        {
            if (ReviewLb.SelectedItem != null)
            {
                reviewManager.RemoveReview(reviews[ReviewLb.SelectedIndex]);
                homePage.OpenChildForm(new CheckReviewPage(user, homePage));
            }
        }

        private void FlagBtn_Click(object sender, EventArgs e)
        {
            if(ReviewLb.SelectedItem != null)
            {
                if (reviews[ReviewLb.SelectedIndex].IsFlagged != false) 
                {
                    MessageBox.Show("this review is already flagged");
                    return;
                }
                reviewManager.FlagReview(reviews[ReviewLb.SelectedIndex]);
				homePage.OpenChildForm(new CheckReviewPage(user, homePage));
				MessageBox.Show("review has been flagged");
            }
        }
    }
}
