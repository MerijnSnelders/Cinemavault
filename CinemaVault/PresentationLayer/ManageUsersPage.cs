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
using System.Windows;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;

namespace PresentationLayer
{
	public partial class ManageUsersPage : Form
	{
		private HomePage homePage;
		private UserManager userManager;
		private List<User> users;
		public ManageUsersPage(HomePage home, UserManager userManager)
		{
			InitializeComponent();
			homePage = home;
			this.userManager = userManager;
			users = new List<User>();
			foreach (User user in this.userManager.GetAllUsers())
			{
				users.Add(user);
				UserLb.Items.Add(user.Username);
			}
		}

		private void UserLb_SelectedIndexChanged(object sender, EventArgs e)
		{
			DisableUser();
			if (UserLb.SelectedItem != null)
			{
				ShowUser(users[UserLb.SelectedIndex]);
			}
		}

		private void ShowUser(User user)
		{
			UserNameTb.Text = user.Username;
			UserNameTb.Visible = true;
			DescriptionTb.Text = user.Description;
			DescriptionTb.Visible = true;
			EmailTb.Text = user.Email;
			EmailTb.Visible = true;
			FirstNameTb.Text = user.Firstname;
			FirstNameTb.Visible = true;
			LastNameTb.Text = user.Lastname;
			LastNameTb.Visible = true;
			CheckReviewsBtn.Visible = true;
		}
		private void EnableUser()
		{
			UserNameTb.Enabled = true;
			DescriptionTb.Enabled = true;
			EmailTb.Enabled = true;
			FirstNameTb.Enabled = true;
			LastNameTb.Enabled = true;
			ConfirmUpdateBtn.Visible = true;
		}
		private void DisableUser()
		{
			UserNameTb.Enabled = false;
			DescriptionTb.Enabled = false;
			EmailTb.Enabled = false;
			FirstNameTb.Enabled = false;
			LastNameTb.Enabled = false;
			ConfirmUpdateBtn.Visible = false;
		}

		private void UpdateUserBtn_Click(object sender, EventArgs e)
		{
			if (UserLb.SelectedItem != null)
			{
				EnableUser();
			}
		}

		private void DeleteUserBtn_Click(object sender, EventArgs e)
		{
			if (UserLb.SelectedItem != null)
			{
				try
				{
                    userManager.RemoveUser(users[UserLb.SelectedIndex]);
                }
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
				homePage.OpenChildForm(new ManageUsersPage(homePage, userManager));
			}
		}

		private void ConfirmUpdateBtn_Click(object sender, EventArgs e)
		{
			try
			{
				userManager.UserCheck(users[UserLb.SelectedIndex].Id, UserNameTb.Text, EmailTb.Text, FirstNameTb.Text, LastNameTb.Text, DescriptionTb.Text, false);
			}
			catch(Exception ex)
			{
                MessageBox.Show(ex.Message);
            }
			userManager.UpdateUser(users[UserLb.SelectedIndex].Id, UserNameTb.Text, EmailTb.Text, FirstNameTb.Text, LastNameTb.Text, DescriptionTb.Text, false);
			homePage.OpenChildForm(new ManageUsersPage(homePage, userManager));
		}

		private void CheckReviewsBtn_Click(object sender, EventArgs e)
		{
			homePage.OpenChildForm(new CheckReviewPage(userManager.GetUser(users[UserLb.SelectedIndex].Id), homePage));
		}
	}
}
