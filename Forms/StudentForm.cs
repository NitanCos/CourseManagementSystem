using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using CourseManagementSystem.Data;
using CourseManagementSystem.Models;

namespace CourseManagementSystem.Forms
{
    public partial class StudentForm : Form
    {
        private readonly string _studentId;
        public StudentForm(string userStudentId)
        {
            InitializeComponent();
            _studentId = userStudentId;
        }
        private async void StudentForm_Load(object sender, EventArgs e)
        {
            await LoadStudentDataAsync();
        }


        private async Task LoadStudentDataAsync()
        {
            try
            {
                await using var context = new CseDeptContext();
                var student = await context.Students
                    .FirstOrDefaultAsync(s => s.StudentId == _studentId);

                if (student != null)
                {
                    StudentNameLabel.Text = student.StudentName ?? "N/A";
                    StudentIDLabel.Text = student.StudentId ?? "N/A";
                    StudentMajorLabel.Text = student.Major ?? "N/A";
                    StudentGradeLabel.Text = student.SchoolYear ?? "N/A";
                    StudentEmailLabel.Text = student.Email ?? "N/A";

                    if (student.Simage != null)
                    {
                        using (var ms = new MemoryStream(student.Simage))
                        {
                            StudentPictureBox.Image = Image.FromStream(ms);
                        }
                    }

                    // 顯示已選課程
                    var enrolledCourses = await context.StudentCourses
                        .Where(sc => sc.StudentId == _studentId)
                        .Join(context.Courses,
                            sc => sc.CourseId,
                            c => c.CourseId,
                            (sc, c) => new
                            {
                                SCourseId = sc.SCourseId,
                                CourseId = c.CourseId,
                                CourseName = c.CourseName,
                                Credit = c.Credit,
                                Classroom = c.Classroom,
                                Schedule = c.Schedule,
                                Major = sc.Major
                            })
                        .ToListAsync();

                    CourseDataGridView.DataSource = enrolledCourses;
                    CourseDataGridView.Columns["SCourseId"].HeaderText = "Course ID";
                    CourseDataGridView.Columns["CourseName"].HeaderText = "Course Name";
                    CourseDataGridView.Columns["Credit"].HeaderText = "Credit";
                    CourseDataGridView.Columns["Classroom"].HeaderText = "Classroom";
                    CourseDataGridView.Columns["Schedule"].HeaderText = "Schedule";
                    CourseDataGridView.Columns["Major"].HeaderText = "Major";

                    // 填充 ScheduleComboBox
                    var allCourses = await context.Courses.ToListAsync();
                    var schedules = allCourses
                        .Select(c => c.Schedule)
                        .Where(s => s != null && s.Contains(" "))
                        .Select(s => s.Split(' ')[0])
                        .Distinct()
                        .Where(s => s != null)
                        .ToList();
                    var dayOrder = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" };
                    ScheduleComboBox.Items.Clear();
                    ScheduleComboBox.Items.Add("All");
                    ScheduleComboBox.Items.AddRange(schedules
                        .OrderBy(s => Array.IndexOf(dayOrder, s))
                        .Select(s => (object)s)
                        .ToArray());
                    ScheduleComboBox.SelectedIndex = 0;

                    // 初始顯示所有可用課程
                    var allAvailableCourses = await context.Courses
                        .Where(c => c.Enrollment > 0)
                        .ToListAsync();
                    var enrolledCourseIds = enrolledCourses.Select(ec => ec.CourseId).ToList();
                    var availableCourses = allAvailableCourses
                        .Where(c => !enrolledCourseIds.Contains(c.CourseId))
                        .Select(c => new
                        {
                            CourseId = c.CourseId,
                            CourseName = c.CourseName,
                            Credit = c.Credit,
                            Classroom = c.Classroom,
                            Schedule = c.Schedule,
                            Enrollment = c.Enrollment
                        })
                        .ToList();

                    CourseListDataGridView.DataSource = availableCourses;
                    CourseListDataGridView.Columns["CourseId"].HeaderText = "Course ID";
                    CourseListDataGridView.Columns["CourseName"].HeaderText = "Course Name";
                    CourseListDataGridView.Columns["Credit"].HeaderText = "Credit";
                    CourseListDataGridView.Columns["Classroom"].HeaderText = "Classroom";
                    CourseListDataGridView.Columns["Schedule"].HeaderText = "Schedule";
                    CourseListDataGridView.Columns["Enrollment"].HeaderText = "Available Seats";
                }
                else
                {
                    MessageBox.Show("Student data not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}");
            }
        }
        private void ScheduleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterCoursesAsync().ConfigureAwait(false);
        }

        private async Task FilterCoursesAsync()
        {
            try
            {
                await using var context = new CseDeptContext();
                var student = await context.Students
                    .FirstOrDefaultAsync(s => s.StudentId == _studentId);

                if (student != null)
                {
                    var enrolledCourses = await context.StudentCourses
                        .Where(sc => sc.StudentId == _studentId)
                        .Join(context.Courses,
                            sc => sc.CourseId,
                            c => c.CourseId,
                            (sc, c) => new { CourseId = c.CourseId })
                        .ToListAsync();
                    var enrolledCourseIds = enrolledCourses.Select(ec => ec.CourseId).ToList();

                    var allCourses = await context.Courses
                        .Where(c => c.Enrollment > 0)
                        .ToListAsync();
                    var availableCourses = allCourses
                        .Where(c => !enrolledCourseIds.Contains(c.CourseId));

                    // 根據 ScheduleComboBox 篩選
                    string? selectedSchedule = ScheduleComboBox.SelectedItem?.ToString(); // 可為 null
                    if (selectedSchedule != "All" && !string.IsNullOrEmpty(selectedSchedule))
                    {
                        availableCourses = availableCourses
                            .Where(c => c.Schedule != null && c.Schedule.Split(' ')[0] == selectedSchedule);
                    }

                    var displayCourses = availableCourses
                        .Select(c => new
                        {
                            CourseId = c.CourseId,
                            CourseName = c.CourseName,
                            Credit = c.Credit,
                            Classroom = c.Classroom,
                            Schedule = c.Schedule,
                            Enrollment = c.Enrollment
                        })
                        .ToList();

                    CourseListDataGridView.DataSource = displayCourses;
                    CourseListDataGridView.Columns["CourseId"].HeaderText = "Course ID";
                    CourseListDataGridView.Columns["CourseName"].HeaderText = "Course Name";
                    CourseListDataGridView.Columns["Credit"].HeaderText = "Credit";
                    CourseListDataGridView.Columns["Classroom"].HeaderText = "Classroom";
                    CourseListDataGridView.Columns["Schedule"].HeaderText = "Schedule";
                    CourseListDataGridView.Columns["Enrollment"].HeaderText = "Available Seats";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering courses: {ex.Message}");
            }
        }

        private async void UploadStudentPictureButton_Click(object sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                    Title = "Select a Picture"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using var ms = new MemoryStream();
                    using (var image = Image.FromFile(openFileDialog.FileName))
                    {
                        image.Save(ms, image.RawFormat);
                        byte[] imageBytes = ms.ToArray();

                        await using var context = new CseDeptContext();
                        var student = await context.Students
                            .FirstOrDefaultAsync(s => s.StudentId == _studentId);

                        if (student != null)
                        {
                            student.Simage = imageBytes;
                            await context.SaveChangesAsync();
                            using (var updatedMs = new MemoryStream(student.Simage))
                            {
                                StudentPictureBox.Image = Image.FromStream(updatedMs);
                            }
                            MessageBox.Show("Picture updated successfully.");
                            await LoadStudentDataAsync();
                        }
                        else
                        {
                            MessageBox.Show("Student not found.");
                        }
                    }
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
                if (CourseDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a course to delete.");
                    return;
                }

                var selectedRow = CourseDataGridView.SelectedRows[0];
                var sCourseId = selectedRow.Cells["SCourseId"].Value?.ToString(); // 改為 string 類型
                var courseId = selectedRow.Cells["CourseId"].Value?.ToString();

                if (string.IsNullOrEmpty(sCourseId) || string.IsNullOrEmpty(courseId))
                {
                    MessageBox.Show("Invalid course selection.");
                    return;
                }

                var confirmResult = MessageBox.Show("Are you sure you want to drop this course?", "Confirm Deletion", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    await using var context = new CseDeptContext();
                    using var transaction = await context.Database.BeginTransactionAsync();

                    try
                    {
                        var courseToDelete = await context.StudentCourses
                            .FirstOrDefaultAsync(sc => sc.SCourseId == sCourseId && sc.StudentId == _studentId);

                        if (courseToDelete != null)
                        {
                            var course = await context.Courses
                                .FirstOrDefaultAsync(c => c.CourseId == courseId);
                            if (course != null)
                            {
                                course.Enrollment += 1; // 退選後增加名額
                            }

                            context.StudentCourses.Remove(courseToDelete);
                            await context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            MessageBox.Show("Course dropped successfully.");
                            await LoadStudentDataAsync();
                        }
                        else
                        {
                            MessageBox.Show("Course not found or you are not authorized to drop it.");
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

        private async void AddCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (CourseListDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a course to add.");
                    return;
                }

                var selectedRow = CourseListDataGridView.SelectedRows[0];
                var courseId = selectedRow.Cells["CourseId"].Value?.ToString();
                if (string.IsNullOrEmpty(courseId))
                {
                    MessageBox.Show("Invalid course selection.");
                    return;
                }

                await using var context = new CseDeptContext();
                var course = await context.Courses
                    .FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (course == null || course.Enrollment <= 0)
                {
                    MessageBox.Show("Course not available or no seats left.");
                    return;
                }

                // 檢查是否已選該課程
                var isEnrolled = await context.StudentCourses
                    .AnyAsync(sc => sc.StudentId == _studentId && sc.CourseId == courseId);
                if (isEnrolled)
                {
                    MessageBox.Show("You are already enrolled in this course.");
                    return;
                }

                // 生成時間-ID
                string timeId = DateTime.Now.ToString("yyyyMMddHHmmss"); // 當前時間
                string newSCourseId = $"{timeId}-{_studentId}-{courseId}"; // 格式: YYYYMMDDHHMMSS-StudentId-CourseId

                // 插入新選課記錄
                var newStudentCourse = new StudentCourse
                {
                    SCourseId = newSCourseId, // 使用時間-ID
                    StudentId = _studentId,
                    CourseId = courseId,
                    Credit = course.Credit,
                    Major = (await context.Students.FirstOrDefaultAsync(s => s.StudentId == _studentId))?.Major
                };
                context.StudentCourses.Add(newStudentCourse);

                // 更新課程名額
                course.Enrollment -= 1;
                await context.SaveChangesAsync();

                MessageBox.Show($"Successfully enrolled in {course.CourseName}.");
                await LoadStudentDataAsync();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding course: {ex.Message}");
            }
        }
    }
}
