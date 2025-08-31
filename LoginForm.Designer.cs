namespace CourseManagementSystem
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Title = new Label();
            Subtitle = new Label();
            UserNamelabel = new Label();
            LoginBox = new GroupBox();
            ForgetPasswordLinkLabel = new LinkLabel();
            LoginButton = new Button();
            PasswordTextBox = new TextBox();
            UserNameTextBox = new TextBox();
            PasswordLabel = new Label();
            LoginBox.SuspendLayout();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.BackColor = Color.Transparent;
            Title.Enabled = false;
            Title.Font = new Font("Comic Sans MS", 24F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            Title.ForeColor = SystemColors.ControlText;
            Title.Location = new Point(134, 27);
            Title.Name = "Title";
            Title.Size = new Size(456, 45);
            Title.TabIndex = 0;
            Title.Text = "Course Management System";
            // 
            // Subtitle
            // 
            Subtitle.AutoSize = true;
            Subtitle.BackColor = Color.Transparent;
            Subtitle.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Subtitle.Location = new Point(310, 11);
            Subtitle.Name = "Subtitle";
            Subtitle.Size = new Size(82, 38);
            Subtitle.TabIndex = 1;
            Subtitle.Text = "Login";
            // 
            // UserNamelabel
            // 
            UserNamelabel.AutoSize = true;
            UserNamelabel.BackColor = Color.Transparent;
            UserNamelabel.Enabled = false;
            UserNamelabel.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserNamelabel.ForeColor = SystemColors.ControlText;
            UserNamelabel.Location = new Point(29, 69);
            UserNamelabel.Name = "UserNamelabel";
            UserNamelabel.Size = new Size(108, 29);
            UserNamelabel.TabIndex = 2;
            UserNamelabel.Text = "Username";
            // 
            // LoginBox
            // 
            LoginBox.Controls.Add(PasswordLabel);
            LoginBox.Controls.Add(ForgetPasswordLinkLabel);
            LoginBox.Controls.Add(LoginButton);
            LoginBox.Controls.Add(PasswordTextBox);
            LoginBox.Controls.Add(UserNameTextBox);
            LoginBox.Controls.Add(UserNamelabel);
            LoginBox.Controls.Add(Subtitle);
            LoginBox.Location = new Point(12, 98);
            LoginBox.Name = "LoginBox";
            LoginBox.Size = new Size(694, 278);
            LoginBox.TabIndex = 3;
            LoginBox.TabStop = false;
            // 
            // ForgetPasswordLinkLabel
            // 
            ForgetPasswordLinkLabel.AutoSize = true;
            ForgetPasswordLinkLabel.Font = new Font("Comic Sans MS", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            ForgetPasswordLinkLabel.Location = new Point(29, 246);
            ForgetPasswordLinkLabel.Name = "ForgetPasswordLinkLabel";
            ForgetPasswordLinkLabel.Size = new Size(221, 17);
            ForgetPasswordLinkLabel.TabIndex = 7;
            ForgetPasswordLinkLabel.TabStop = true;
            ForgetPasswordLinkLabel.Text = "Forget your password ? CHECK HERE!!";
            ForgetPasswordLinkLabel.LinkClicked += ForgetPasswordLinkLabel_LinkClicked;
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginButton.Location = new Point(552, 232);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(88, 31);
            LoginButton.TabIndex = 6;
            LoginButton.Text = "Done";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.BorderStyle = BorderStyle.FixedSingle;
            PasswordTextBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTextBox.Location = new Point(174, 133);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(466, 30);
            PasswordTextBox.TabIndex = 5;
            PasswordTextBox.KeyDown += PasswordTextBox_KeyDown;
            // 
            // UserNameTextBox
            // 
            UserNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            UserNameTextBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserNameTextBox.Location = new Point(174, 72);
            UserNameTextBox.Name = "UserNameTextBox";
            UserNameTextBox.Size = new Size(466, 30);
            UserNameTextBox.TabIndex = 4;
            UserNameTextBox.KeyDown += UserNameTextBox_KeyDown;
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.BackColor = Color.Transparent;
            PasswordLabel.Enabled = false;
            PasswordLabel.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordLabel.Location = new Point(29, 133);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(103, 29);
            PasswordLabel.TabIndex = 3;
            PasswordLabel.Text = "Password";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(718, 388);
            Controls.Add(Title);
            Controls.Add(LoginBox);
            Name = "LoginForm";
            Text = "LoginForm";
            LoginBox.ResumeLayout(false);
            LoginBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label Subtitle;
        private Label UserNamelabel;
        private GroupBox LoginBox;
        private Label PasswordLabel;
        private TextBox UserNameTextBox;
        private TextBox PasswordTextBox;
        private LinkLabel ForgetPasswordLinkLabel;
        private Button LoginButton;
    }
}
