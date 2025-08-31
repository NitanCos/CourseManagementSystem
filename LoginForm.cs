using BCrypt.Net;
using CourseManagementSystem.Data;
using CourseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using CourseManagementSystem.Forms;
using CourseManagementSystem.Helpers;

namespace CourseManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                var username = UserNameTextBox.Text.Trim();
                var password = PasswordTextBox.Text;
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Username and password cannot be empty.");
                    return;
                }

                await using var context = new CseDeptContext();

                var user = await context.LogIns
                    .FirstOrDefaultAsync(u => u.UserName == username);

                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }

                var credentials = await context.UserCredentials
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.UserName == username);

                if (credentials == null)
                {
                    if (string.IsNullOrEmpty(user.PassWord))
                    {
                        MessageBox.Show("No password found for this user. Please reset your password.");
                        return;
                    }

                    if (user.PassWord != password)
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }

                    var hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.PassWord);
                    var newCredentials = new UserCredentials
                    {
                        UserName = username,
                        HashedPassword = hashedPassword,
                        HashAlgorithm = "bcrypt"
                    };
                    context.UserCredentials.Add(newCredentials);

                    user.PassWord = null;
                    await context.SaveChangesAsync();
                }
                else
                {
                    if (!BCrypt.Net.BCrypt.Verify(password, credentials.HashedPassword))
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }
                }

                this.Hide(); // 隱藏登入表單

                Form? subForm = null;
                if (!string.IsNullOrEmpty(user.FacultyId))
                {
                    subForm = new FacultyForm(user.FacultyId);
                }
                else if (!string.IsNullOrEmpty(user.StudentId))
                {
                    subForm = new StudentForm(user.StudentId);
                }
                else
                {
                    MessageBox.Show("No role assigned to this user.");
                    return;
                }

                MessageBox.Show("Login successful!");

                // 使用 ShowDialog() 開啟子表單，阻塞直到關閉
                subForm.ShowDialog();

                // 子表單關閉後，返回顯示登入表單
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}");
            }
        }

        private void ForgetPasswordLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var resetForm = new ResetPasswordForm();
            resetForm.ShowDialog(); // 模態開啟，重置密碼表單
        }

        private void UserNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginButton_Click(sender, e); // 觸發登入邏輯
                e.Handled = true; // 阻止 Enter 預設行為
            }
        }

        private void PasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginButton_Click(sender, e); // 觸發登入邏輯
                e.Handled = true; // 阻止 Enter 預設行為
            }
        }
    }
}
