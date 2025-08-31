using CourseManagementSystem.Data;
using CourseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseManagementSystem.Forms
{
    public partial class ResetPasswordForm : Form
    {
        public ResetPasswordForm()
        {
            InitializeComponent();
        }

        private async void ResetPasswordButton_Click(object sender, EventArgs e)
        {
            try
            {
                string id = IDTextBox.Text.Trim();
                string newPassword = NewPasswordTextBox.Text.Trim();
                string confirmPassword = ConfirmPasswordTextBox.Text.Trim();

                // 驗證輸入
                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirm password do not match.");
                    return;
                }

                await using var context = new CseDeptContext();

                // 檢查 ID 是否存在 (faculty_id 或 student_id)
                var user = await context.LogIns
                    .FirstOrDefaultAsync(u => u.FacultyId == id || u.StudentId == id);

                if (user == null)
                {
                    MessageBox.Show("ID does not exist.");
                    return;
                }

                // 顯示確認訊息
                var confirmResult = MessageBox.Show($"Will change your password to {newPassword}", "Confirm Password Change", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    // 生成新的 bcrypt 雜湊
                    var hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

                    // 更新或創建 UserCredentials 記錄
                    var credentials = await context.UserCredentials
                        .FirstOrDefaultAsync(c => c.UserName == user.UserName);
                    if (credentials == null)
                    {
                        credentials = new UserCredentials
                        {
                            UserName = user.UserName,
                            HashedPassword = hashedPassword,
                            HashAlgorithm = "bcrypt"
                        };
                        context.UserCredentials.Add(credentials);
                    }
                    else
                    {
                        credentials.HashedPassword = hashedPassword; // 更新現有雜湊
                    }

                    // 清除舊的 PassWord（若存在）
                    user.PassWord = null;
                    await context.SaveChangesAsync();

                    MessageBox.Show($"Successful change, your password has been changed to {newPassword}");
                }
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}
