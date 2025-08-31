namespace CourseManagementSystem.Forms
{
    partial class StudentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            BasicInfoBox = new GroupBox();
            UploadStudentPictureButton = new Button();
            StudentEmailLabel = new Label();
            EmailLabel = new Label();
            StudentGradeLabel = new Label();
            GradeLabel = new Label();
            StudentMajorLabel = new Label();
            MajorLabel = new Label();
            StudentIDLabel = new Label();
            IDLabel = new Label();
            StudentNameLabel = new Label();
            NameLabel = new Label();
            StudentPictureBox = new PictureBox();
            studentCourseBindingSource = new BindingSource(components);
            StudentTabControl = new TabControl();
            SelectedCourse = new TabPage();
            DelectCourseButton = new Button();
            CourseDataGridView = new DataGridView();
            CourseList = new TabPage();
            AddCourseButton = new Button();
            ScheduleComboBox = new ComboBox();
            ScheduleFilterLabel = new Label();
            CourseListDataGridView = new DataGridView();
            courseBindingSource = new BindingSource(components);
            BasicInfoBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StudentPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)studentCourseBindingSource).BeginInit();
            StudentTabControl.SuspendLayout();
            SelectedCourse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CourseDataGridView).BeginInit();
            CourseList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CourseListDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)courseBindingSource).BeginInit();
            SuspendLayout();
            // 
            // BasicInfoBox
            // 
            BasicInfoBox.Controls.Add(UploadStudentPictureButton);
            BasicInfoBox.Controls.Add(StudentEmailLabel);
            BasicInfoBox.Controls.Add(EmailLabel);
            BasicInfoBox.Controls.Add(StudentGradeLabel);
            BasicInfoBox.Controls.Add(GradeLabel);
            BasicInfoBox.Controls.Add(StudentMajorLabel);
            BasicInfoBox.Controls.Add(MajorLabel);
            BasicInfoBox.Controls.Add(StudentIDLabel);
            BasicInfoBox.Controls.Add(IDLabel);
            BasicInfoBox.Controls.Add(StudentNameLabel);
            BasicInfoBox.Controls.Add(NameLabel);
            BasicInfoBox.Controls.Add(StudentPictureBox);
            BasicInfoBox.Location = new Point(12, 12);
            BasicInfoBox.Name = "BasicInfoBox";
            BasicInfoBox.Size = new Size(810, 217);
            BasicInfoBox.TabIndex = 0;
            BasicInfoBox.TabStop = false;
            // 
            // UploadStudentPictureButton
            // 
            UploadStudentPictureButton.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UploadStudentPictureButton.Location = new Point(218, 178);
            UploadStudentPictureButton.Name = "UploadStudentPictureButton";
            UploadStudentPictureButton.Size = new Size(81, 33);
            UploadStudentPictureButton.TabIndex = 11;
            UploadStudentPictureButton.Text = "Upload";
            UploadStudentPictureButton.UseVisualStyleBackColor = true;
            UploadStudentPictureButton.Click += UploadStudentPictureButton_Click;
            // 
            // StudentEmailLabel
            // 
            StudentEmailLabel.AutoSize = true;
            StudentEmailLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentEmailLabel.Location = new Point(274, 104);
            StudentEmailLabel.Name = "StudentEmailLabel";
            StudentEmailLabel.Size = new Size(0, 23);
            StudentEmailLabel.TabIndex = 10;
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmailLabel.Location = new Point(218, 104);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(49, 23);
            EmailLabel.TabIndex = 9;
            EmailLabel.Text = "Email";
            // 
            // StudentGradeLabel
            // 
            StudentGradeLabel.AutoSize = true;
            StudentGradeLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentGradeLabel.Location = new Point(280, 81);
            StudentGradeLabel.Name = "StudentGradeLabel";
            StudentGradeLabel.Size = new Size(0, 23);
            StudentGradeLabel.TabIndex = 8;
            // 
            // GradeLabel
            // 
            GradeLabel.AutoSize = true;
            GradeLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GradeLabel.Location = new Point(220, 81);
            GradeLabel.Name = "GradeLabel";
            GradeLabel.Size = new Size(54, 23);
            GradeLabel.TabIndex = 7;
            GradeLabel.Text = "Grade";
            // 
            // StudentMajorLabel
            // 
            StudentMajorLabel.AutoSize = true;
            StudentMajorLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentMajorLabel.Location = new Point(279, 58);
            StudentMajorLabel.Name = "StudentMajorLabel";
            StudentMajorLabel.Size = new Size(0, 23);
            StudentMajorLabel.TabIndex = 6;
            // 
            // MajorLabel
            // 
            MajorLabel.AutoSize = true;
            MajorLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MajorLabel.Location = new Point(218, 58);
            MajorLabel.Name = "MajorLabel";
            MajorLabel.Size = new Size(55, 23);
            MajorLabel.TabIndex = 5;
            MajorLabel.Text = "Major";
            // 
            // StudentIDLabel
            // 
            StudentIDLabel.AutoSize = true;
            StudentIDLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentIDLabel.Location = new Point(318, 35);
            StudentIDLabel.Name = "StudentIDLabel";
            StudentIDLabel.Size = new Size(0, 23);
            StudentIDLabel.TabIndex = 4;
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IDLabel.Location = new Point(218, 35);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(94, 23);
            IDLabel.TabIndex = 3;
            IDLabel.Text = "Student ID";
            // 
            // StudentNameLabel
            // 
            StudentNameLabel.AutoSize = true;
            StudentNameLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentNameLabel.Location = new Point(274, 12);
            StudentNameLabel.Name = "StudentNameLabel";
            StudentNameLabel.Size = new Size(0, 23);
            StudentNameLabel.TabIndex = 2;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NameLabel.Location = new Point(218, 12);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(50, 23);
            NameLabel.TabIndex = 1;
            NameLabel.Text = "Name";
            // 
            // StudentPictureBox
            // 
            StudentPictureBox.Location = new Point(6, 11);
            StudentPictureBox.Name = "StudentPictureBox";
            StudentPictureBox.Size = new Size(200, 200);
            StudentPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            StudentPictureBox.TabIndex = 0;
            StudentPictureBox.TabStop = false;
            // 
            // studentCourseBindingSource
            // 
            studentCourseBindingSource.DataSource = typeof(Models.StudentCourse);
            // 
            // StudentTabControl
            // 
            StudentTabControl.Controls.Add(SelectedCourse);
            StudentTabControl.Controls.Add(CourseList);
            StudentTabControl.Location = new Point(12, 235);
            StudentTabControl.Name = "StudentTabControl";
            StudentTabControl.SelectedIndex = 0;
            StudentTabControl.Size = new Size(810, 376);
            StudentTabControl.TabIndex = 3;
            // 
            // SelectedCourse
            // 
            SelectedCourse.Controls.Add(DelectCourseButton);
            SelectedCourse.Controls.Add(CourseDataGridView);
            SelectedCourse.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectedCourse.Location = new Point(4, 24);
            SelectedCourse.Name = "SelectedCourse";
            SelectedCourse.Padding = new Padding(3);
            SelectedCourse.Size = new Size(802, 348);
            SelectedCourse.TabIndex = 0;
            SelectedCourse.Text = "SelectedCourse";
            SelectedCourse.UseVisualStyleBackColor = true;
            // 
            // DelectCourseButton
            // 
            DelectCourseButton.Location = new Point(6, 297);
            DelectCourseButton.Name = "DelectCourseButton";
            DelectCourseButton.Size = new Size(99, 45);
            DelectCourseButton.TabIndex = 3;
            DelectCourseButton.Text = "Delect";
            DelectCourseButton.UseVisualStyleBackColor = true;
            DelectCourseButton.Click += DelectCourseButton_Click;
            // 
            // CourseDataGridView
            // 
            CourseDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CourseDataGridView.Location = new Point(6, 6);
            CourseDataGridView.Name = "CourseDataGridView";
            CourseDataGridView.Size = new Size(779, 285);
            CourseDataGridView.TabIndex = 2;
            // 
            // CourseList
            // 
            CourseList.Controls.Add(AddCourseButton);
            CourseList.Controls.Add(ScheduleComboBox);
            CourseList.Controls.Add(ScheduleFilterLabel);
            CourseList.Controls.Add(CourseListDataGridView);
            CourseList.Location = new Point(4, 24);
            CourseList.Name = "CourseList";
            CourseList.Padding = new Padding(3);
            CourseList.Size = new Size(802, 348);
            CourseList.TabIndex = 1;
            CourseList.Text = "CourseList";
            CourseList.UseVisualStyleBackColor = true;
            // 
            // AddCourseButton
            // 
            AddCourseButton.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddCourseButton.Location = new Point(696, 4);
            AddCourseButton.Name = "AddCourseButton";
            AddCourseButton.Size = new Size(99, 45);
            AddCourseButton.TabIndex = 4;
            AddCourseButton.Text = "Add";
            AddCourseButton.UseVisualStyleBackColor = true;
            AddCourseButton.Click += AddCourseButton_Click;
            // 
            // ScheduleComboBox
            // 
            ScheduleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            ScheduleComboBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ScheduleComboBox.FormattingEnabled = true;
            ScheduleComboBox.Location = new Point(140, 10);
            ScheduleComboBox.Name = "ScheduleComboBox";
            ScheduleComboBox.Size = new Size(127, 31);
            ScheduleComboBox.TabIndex = 2;
            ScheduleComboBox.SelectedIndexChanged += ScheduleComboBox_SelectedIndexChanged;
            // 
            // ScheduleFilterLabel
            // 
            ScheduleFilterLabel.AutoSize = true;
            ScheduleFilterLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ScheduleFilterLabel.Location = new Point(11, 13);
            ScheduleFilterLabel.Name = "ScheduleFilterLabel";
            ScheduleFilterLabel.Size = new Size(123, 23);
            ScheduleFilterLabel.TabIndex = 1;
            ScheduleFilterLabel.Text = "Schedule Filter";
            // 
            // CourseListDataGridView
            // 
            CourseListDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CourseListDataGridView.Location = new Point(11, 54);
            CourseListDataGridView.Name = "CourseListDataGridView";
            CourseListDataGridView.Size = new Size(784, 288);
            CourseListDataGridView.TabIndex = 0;
            // 
            // courseBindingSource
            // 
            courseBindingSource.DataSource = typeof(Models.Course);
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(833, 617);
            Controls.Add(StudentTabControl);
            Controls.Add(BasicInfoBox);
            Name = "StudentForm";
            Text = "StudentForm";
            Load += StudentForm_Load;
            BasicInfoBox.ResumeLayout(false);
            BasicInfoBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)StudentPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)studentCourseBindingSource).EndInit();
            StudentTabControl.ResumeLayout(false);
            SelectedCourse.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CourseDataGridView).EndInit();
            CourseList.ResumeLayout(false);
            CourseList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CourseListDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)courseBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox BasicInfoBox;
        private Label StudentNameLabel;
        private Label NameLabel;
        private PictureBox StudentPictureBox;
        private Label StudentEmailLabel;
        private Label EmailLabel;
        private Label StudentGradeLabel;
        private Label GradeLabel;
        private Label StudentMajorLabel;
        private Label MajorLabel;
        private Label StudentIDLabel;
        private Label IDLabel;
        private Button UploadStudentPictureButton;
        private BindingSource studentCourseBindingSource;
        private TabControl StudentTabControl;
        private TabPage SelectedCourse;
        private DataGridView CourseDataGridView;
        private TabPage CourseList;
        private Button DelectCourseButton;
        private ComboBox ScheduleComboBox;
        private Label ScheduleFilterLabel;
        private DataGridView CourseListDataGridView;
        private BindingSource courseBindingSource;
        private Button AddCourseButton;
    }
}