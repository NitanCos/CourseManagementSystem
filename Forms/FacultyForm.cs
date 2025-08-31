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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseManagementSystem.Forms
{
    public partial class FacultyForm : Form
    {
        private readonly string _facultyId;
        public FacultyForm(string userFacultyId)
        {
            InitializeComponent();
            _facultyId = userFacultyId;
        }
        private async void FacultyForm_Load(object sender, EventArgs e)
        {
            await LoadFacultyDataAsync();
        }
        private async Task LoadFacultyDataAsync()
        {
            try
            {
                await using var context = new CseDeptContext();
                var faculty = await context.Faculties
                    .FirstOrDefaultAsync(f => f.FacultyId == _facultyId);

                if (faculty != null)
                {
                    FacultyNameLabel.Text = faculty.FacultyName ?? "N/A";
                    FacultyIdLabel.Text = faculty.FacultyId ?? "N/A";
                    FacultyOfficeLabel.Text = faculty.Office ?? "N/A";
                    FacultyTitleLabel.Text = faculty.Title ?? "N/A";
                    FacultyPhoneLabel.Text = faculty.Phone ?? "N/A";
                    FacultyEmailLabel.Text = faculty.Email ?? "N/A";
                    FacultyCollegeLabel.Text = faculty.College ?? "N/A";

                    if (faculty.FImage != null)
                    {
                        using (var ms = new MemoryStream(faculty.FImage))
                        {
                            FacultyPictureBox.Image = Image.FromStream(ms);
                        }
                    }

                    var facultyCourses = await context.Courses
                        .Where(c => c.FacultyId == _facultyId)
                        .Select(c => new
                        {
                            CourseId = c.CourseId,
                            CourseName = c.CourseName,
                            Credit = c.Credit,
                            Classroom = c.Classroom,
                            Schedule = c.Schedule,
                            Enrollment = c.Enrollment
                        })
                        .ToListAsync();

                    FacultyCourseDataGridView.DataSource = facultyCourses;
                    FacultyCourseDataGridView.Columns["CourseId"].HeaderText = "Course ID";
                    FacultyCourseDataGridView.Columns["CourseName"].HeaderText = "Course Name";
                    FacultyCourseDataGridView.Columns["Credit"].HeaderText = "Credit";
                    FacultyCourseDataGridView.Columns["Classroom"].HeaderText = "Classroom";
                    FacultyCourseDataGridView.Columns["Schedule"].HeaderText = "Schedule";
                    FacultyCourseDataGridView.Columns["Enrollment"].HeaderText = "Enrollment";

                    var schedules = await context.Courses
                        .Where(c => c.FacultyId == _facultyId)
                        .Select(c => c.Schedule)
                        .Where(s => s != null)
                        .ToListAsync();
                    var dayOrder = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" };
                    ScheduleComboBox.Items.Clear();
                    ScheduleComboBox.Items.Add("All");
                    ScheduleComboBox.Items.AddRange(schedules
                        .Where(s => s.Contains(" "))
                        .Select(s => s.Split(' ')[0])
                        .Distinct()
                        .OrderBy(s => Array.IndexOf(dayOrder, s))
                        .Select(s => (object)s)
                        .ToArray());
                    ScheduleComboBox.SelectedIndex = 0;

                    await UpdateFacultyCourses();
                }
                else
                {
                    MessageBox.Show("Faculty data not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading faculty data: {ex.Message}");
            }
        }
        private void ScheduleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFacultyCourses().ConfigureAwait(false); // 非阻塞更新
        }

        private async Task UpdateFacultyCourses()
        {
            try
            {
                await using var context = new CseDeptContext();
                var facultyCourses = await context.Courses
                    .Where(c => c.FacultyId == _facultyId)
                    .Select(c => new
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        Credit = c.Credit,
                        Classroom = c.Classroom,
                        Schedule = c.Schedule,
                        Enrollment = c.Enrollment
                    })
                    .ToListAsync();

                string? selectedSchedule = ScheduleComboBox.SelectedItem?.ToString();
                if (selectedSchedule != "All" && !string.IsNullOrEmpty(selectedSchedule))
                {
                    facultyCourses = facultyCourses
                        .Where(c => c.Schedule != null && c.Schedule.Split(' ')[0] == selectedSchedule)
                        .ToList();
                }

                FacultyCourseDataGridView.DataSource = facultyCourses;
                FacultyCourseDataGridView.Columns["CourseId"].HeaderText = "Course ID";
                FacultyCourseDataGridView.Columns["CourseName"].HeaderText = "Course Name";
                FacultyCourseDataGridView.Columns["Credit"].HeaderText = "Credit";
                FacultyCourseDataGridView.Columns["Classroom"].HeaderText = "Classroom";
                FacultyCourseDataGridView.Columns["Schedule"].HeaderText = "Schedule";
                FacultyCourseDataGridView.Columns["Enrollment"].HeaderText = "Enrollment";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating faculty courses: {ex.Message}");
            }
        }
        private async void UploadFacultyPictureButton_Click(object sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                    Title = "Select a Picture"
                };

                if (openFileDialog.ShowDialog() != DialogResult.OK) return;
                using var ms = new MemoryStream();
                using var image = Image.FromFile(openFileDialog.FileName);
                image.Save(ms, image.RawFormat);
                byte[] imageBytes = ms.ToArray();

                await using var context = new CseDeptContext();
                var faculty = await context.Faculties
                    .FirstOrDefaultAsync(f => f.FacultyId == _facultyId);

                if (faculty != null)
                {
                    faculty.FImage = imageBytes;
                    await context.SaveChangesAsync();
                    using (var updatedMs = new MemoryStream(faculty.FImage))
                    {
                        FacultyPictureBox.Image = Image.FromStream(updatedMs);
                    }
                    MessageBox.Show("Picture updated successfully.");
                }
                else
                {
                    MessageBox.Show("Faculty not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading picture: {ex.Message}");
            }
        }

        private async void DelectCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (FacultyCourseDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a course to delete.");
                    return;
                }

                var selectedRow = FacultyCourseDataGridView.SelectedRows[0];
                var courseId = selectedRow.Cells["CourseId"].Value?.ToString();
                var courseName = selectedRow.Cells["CourseName"].Value?.ToString();
                var schedule = selectedRow.Cells["Schedule"].Value?.ToString();

                if (string.IsNullOrEmpty(courseId))
                {
                    MessageBox.Show("Invalid course selection.");
                    return;
                }

                var confirmMessage = $"Are you sure you want to delete the following course?\n" +
                                    $"Course ID: {courseId}\n" +
                                    $"Course Name: {courseName ?? "N/A"}\n" +
                                    $"Schedule: {schedule ?? "N/A"}";
                var confirmResult = MessageBox.Show(confirmMessage, "Confirm Deletion", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    await using var context = new CseDeptContext();
                    using var transaction = await context.Database.BeginTransactionAsync();

                    try
                    {
                        var courseToDelete = await context.Courses
                            .FirstOrDefaultAsync(c => c.CourseId == courseId && c.FacultyId == _facultyId);
                        if (courseToDelete != null)
                        {
                            var studentCoursesToDelete = await context.StudentCourses
                                .Where(sc => sc.CourseId == courseId)
                                .ToListAsync();
                            context.StudentCourses.RemoveRange(studentCoursesToDelete);

                            context.Courses.Remove(courseToDelete);
                            await context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            MessageBox.Show("Course deleted successfully.");
                            await LoadFacultyDataAsync();
                        }
                        else
                        {
                            MessageBox.Show("Course not found or you are not authorized to delete it.");
                        }
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting course: {ex.Message}");
            }
        }

        private async void CreateCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 獲取輸入值
                string courseName = CourseNameTextBox.Text.Trim();
                int credit = (int)CreditNumericUpDown.Value;
                string classroom = ClassroomTextBox.Text.Trim();
                string schedule = ScheduleTextBox.Text.Trim();
                if (!int.TryParse(EnrollmentTextBox.Text.Trim(), out int enrollment) || enrollment < 0)
                {
                    MessageBox.Show("Invalid enrollment value.");
                    return;
                }

                // 驗證格式
                if (string.IsNullOrEmpty(courseName))
                {
                    MessageBox.Show("Course name is required.");
                    return;
                }
                if (!Regex.IsMatch(classroom, @"^[A-Za-z]{3}-\d{3}$"))
                {
                    MessageBox.Show("Classroom must be in format 'AAA-301' (three letters-three digits).");
                    return;
                }
                if (!Regex.IsMatch(schedule, @"^(Mon|Tue|Wed|Thu|Fri)\s\d{2}-\d{2}$"))
                {
                    MessageBox.Show("Schedule must be in format 'Day HH-HH' (e.g., 'Wed 10-12').");
                    return;
                }

                // 生成 course_id (隨機英文兩位 + 時間隨機三位數字)
                string timePart = DateTime.Now.ToString("yyyyMMddHHmmss");
                Random random = new Random();
                string randomLetters = new string(Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 2)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
                string randomDigits = random.Next(100, 1000).ToString("D3");
                string courseId = $"{randomLetters}{timePart.Substring(timePart.Length - 3)}{randomDigits}";

                // 顯示確認訊息
                var confirmMessage = $"Are you sure you want to create the following course?\n" +
                                    $"Course ID: {courseId}\n" +
                                    $"Course Name: {courseName}\n" +
                                    $"Credit: {credit}\n" +
                                    $"Classroom: {classroom}\n" +
                                    $"Schedule: {schedule}\n" +
                                    $"Enrollment: {enrollment}";
                var confirmResult = MessageBox.Show(confirmMessage, "Confirm Creation", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    // 創建新課程
                    var newCourse = new Course
                    {
                        CourseId = courseId,
                        CourseName = courseName,
                        Credit = credit,
                        Classroom = classroom,
                        Schedule = schedule,
                        Enrollment = enrollment,
                        FacultyId = _facultyId
                    };

                    await using var context = new CseDeptContext();
                    using var transaction = await context.Database.BeginTransactionAsync();

                    try
                    {
                        context.Courses.Add(newCourse);
                        await context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        MessageBox.Show($"Course '{courseName}' created successfully with ID {courseId}.");
                        await LoadFacultyDataAsync(); // 刷新數據
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating course: {ex.Message}");
            }
        }

        private async void SearchAndEditCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                string searchId = EditIdSearchTextBox.Text.Trim();
                bool isEditMode = !string.IsNullOrEmpty(EditCourseNameTextbox.Text) ||
                                 EditCourseCreditNumericUpDown.Value > 0 ||
                                 !string.IsNullOrEmpty(EditCourseClassroomTextbox.Text) ||
                                 !string.IsNullOrEmpty(EditCourseTimeTextbox.Text) ||
                                 !string.IsNullOrEmpty(EditCourseEnrollmentTextbox.Text);

                await using var context = new CseDeptContext();

                if (string.IsNullOrEmpty(searchId) && !isEditMode)
                {
                    MessageBox.Show("Please enter a Course ID to search or fill in edit fields to update.");
                    return;
                }

                if (!isEditMode)
                {
                    // 搜索模式
                    var course = await context.Courses
                        .FirstOrDefaultAsync(c => c.CourseId == searchId && c.FacultyId == _facultyId);
                    if (course != null)
                    {
                        EditCourseNameTextbox.Text = course.CourseName ?? "";
                        EditCourseCreditNumericUpDown.Value = course.Credit ?? 0;
                        EditCourseClassroomTextbox.Text = course.Classroom ?? "";
                        EditCourseTimeTextbox.Text = course.Schedule ?? "";
                        EditCourseEnrollmentTextbox.Text = course.Enrollment?.ToString() ?? "0";
                        MessageBox.Show($"Course found: {course.CourseId}");
                    }
                    else
                    {
                        MessageBox.Show("Course not found or you are not authorized to edit it.");
                    }
                }
                else
                {
                    // 編輯模式
                    string courseId = searchId;
                    string newCourseName = EditCourseNameTextbox.Text.Trim();
                    if (!int.TryParse(EditCourseEnrollmentTextbox.Text.Trim(), out int newEnrollment) || newEnrollment < 0)
                    {
                        MessageBox.Show("Invalid enrollment value.");
                        return;
                    }
                    if (!int.TryParse(EditCourseCreditNumericUpDown.Value.ToString(), out int newCredit) || newCredit < 0)
                    {
                        MessageBox.Show("Invalid credit value.");
                        return;
                    }
                    string newClassroom = EditCourseClassroomTextbox.Text.Trim();
                    string newSchedule = EditCourseTimeTextbox.Text.Trim();

                    // 驗證格式
                    if (string.IsNullOrEmpty(newCourseName))
                    {
                        MessageBox.Show("Course name is required.");
                        return;
                    }
                    if (!Regex.IsMatch(newClassroom, @"^[A-Za-z]{3}-\d{3}$"))
                    {
                        MessageBox.Show("Classroom must be in format 'AAA-301' (three letters-three digits).");
                        return;
                    }
                    if (!Regex.IsMatch(newSchedule, @"^(Mon|Tue|Wed|Thu|Fri)\s\d{2}-\d{2}$"))
                    {
                        MessageBox.Show("Schedule must be in format 'Day HH-HH' (e.g., 'Wed 10-12').");
                        return;
                    }

                    using var transaction = await context.Database.BeginTransactionAsync();

                    try
                    {
                        var courseToUpdate = await context.Courses
                            .FirstOrDefaultAsync(c => c.CourseId == courseId && c.FacultyId == _facultyId);
                        if (courseToUpdate != null)
                        {
                            var originalValues = new
                            {
                                CourseName = courseToUpdate.CourseName,
                                Credit = courseToUpdate.Credit,
                                Classroom = courseToUpdate.Classroom,
                                Schedule = courseToUpdate.Schedule,
                                Enrollment = courseToUpdate.Enrollment
                            };

                            courseToUpdate.CourseName = newCourseName;
                            courseToUpdate.Credit = newCredit;
                            courseToUpdate.Classroom = newClassroom;
                            courseToUpdate.Schedule = newSchedule;
                            courseToUpdate.Enrollment = newEnrollment;

                            var studentCourses = await context.StudentCourses
                                .Where(sc => sc.CourseId == courseId)
                                .ToListAsync();
                            foreach (var sc in studentCourses)
                            {
                                sc.Credit = newCredit; // 同步更新 credit
                                // major 保持不變，除非有特定邏輯
                            }

                            await context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            var changedFields = new StringBuilder();
                            if (originalValues.CourseName != newCourseName) changedFields.AppendLine($"Course Name: {originalValues.CourseName} → {newCourseName}");
                            if (originalValues.Credit != newCredit) changedFields.AppendLine($"Credit: {originalValues.Credit} → {newCredit}");
                            if (originalValues.Classroom != newClassroom) changedFields.AppendLine($"Classroom: {originalValues.Classroom} → {newClassroom}");
                            if (originalValues.Schedule != newSchedule) changedFields.AppendLine($"Schedule: {originalValues.Schedule} → {newSchedule}");
                            if (originalValues.Enrollment != newEnrollment) changedFields.AppendLine($"Enrollment: {originalValues.Enrollment} → {newEnrollment}");

                            MessageBox.Show($"Course updated successfully.\nChanged fields:\n{changedFields.ToString().Trim()}");
                            await LoadFacultyDataAsync();

                            // 清空輸入欄位
                            EditIdSearchTextBox.Text = "";
                            EditCourseNameTextbox.Text = "";
                            EditCourseCreditNumericUpDown.Value = 0;
                            EditCourseClassroomTextbox.Text = "";
                            EditCourseTimeTextbox.Text = "";
                            EditCourseEnrollmentTextbox.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Course not found or you are not authorized to edit it.");
                        }
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        MessageBox.Show($"Error updating course: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in search/edit operation: {ex.Message}");
            }
        }
    }
}
