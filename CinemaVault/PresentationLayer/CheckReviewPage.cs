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
		private User user;
		public CheckReviewPage(User user)
		{
			InitializeComponent();
			this.user = user;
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

		}

		private void ReviewLb_SelectedIndexChanged(object sender, EventArgs e)
		{
		}
	}
}
