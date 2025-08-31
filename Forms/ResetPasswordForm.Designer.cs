namespace CourseManagementSystem.Forms
{
    partial class ResetPasswordForm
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
            ResetPasswordLabel = new Label();
            ResetPasswordBox = new GroupBox();
            ConfirmPasswordTextBox = new TextBox();
            label1 = new Label();
            ResetPasswordButton = new Button();
            NewPasswordTextBox = new TextBox();
            ResetLabel = new Label();
            IDTextBox = new TextBox();
            YourIDLabel = new Label();
            ResetPasswordBox.SuspendLayout();
            SuspendLayout();
            // 
            // ResetPasswordLabel
            // 
            ResetPasswordLabel.AutoSize = true;
            ResetPasswordLabel.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ResetPasswordLabel.Location = new Point(58, 9);
            ResetPasswordLabel.Name = "ResetPasswordLabel";
            ResetPasswordLabel.Size = new Size(206, 38);
            ResetPasswordLabel.TabIndex = 0;
            ResetPasswordLabel.Text = "ResetPassword";
            // 
            // ResetPasswordBox
            // 
            ResetPasswordBox.Controls.Add(ConfirmPasswordTextBox);
            ResetPasswordBox.Controls.Add(label1);
            ResetPasswordBox.Controls.Add(ResetPasswordButton);
            ResetPasswordBox.Controls.Add(NewPasswordTextBox);
            ResetPasswordBox.Controls.Add(ResetLabel);
            ResetPasswordBox.Controls.Add(IDTextBox);
            ResetPasswordBox.Controls.Add(YourIDLabel);
            ResetPasswordBox.Location = new Point(12, 50);
            ResetPasswordBox.Name = "ResetPasswordBox";
            ResetPasswordBox.Size = new Size(301, 289);
            ResetPasswordBox.TabIndex = 1;
            ResetPasswordBox.TabStop = false;
            // 
            // ConfirmPasswordTextBox
            // 
            ConfirmPasswordTextBox.BorderStyle = BorderStyle.FixedSingle;
            ConfirmPasswordTextBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfirmPasswordTextBox.Location = new Point(6, 181);
            ConfirmPasswordTextBox.Name = "ConfirmPasswordTextBox";
            ConfirmPasswordTextBox.Size = new Size(289, 30);
            ConfirmPasswordTextBox.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 149);
            label1.Name = "label1";
            label1.Size = new Size(248, 29);
            label1.TabIndex = 5;
            label1.Text = "Comfire Reset Password";
            // 
            // ResetPasswordButton
            // 
            ResetPasswordButton.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ResetPasswordButton.Location = new Point(112, 217);
            ResetPasswordButton.Name = "ResetPasswordButton";
            ResetPasswordButton.Size = new Size(75, 62);
            ResetPasswordButton.TabIndex = 4;
            ResetPasswordButton.Text = "Reset";
            ResetPasswordButton.UseVisualStyleBackColor = true;
            ResetPasswordButton.Click += ResetPasswordButton_Click;
            // 
            // NewPasswordTextBox
            // 
            NewPasswordTextBox.BorderStyle = BorderStyle.FixedSingle;
            NewPasswordTextBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NewPasswordTextBox.Location = new Point(6, 116);
            NewPasswordTextBox.Name = "NewPasswordTextBox";
            NewPasswordTextBox.Size = new Size(289, 30);
            NewPasswordTextBox.TabIndex = 3;
            // 
            // ResetLabel
            // 
            ResetLabel.AutoSize = true;
            ResetLabel.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ResetLabel.Location = new Point(6, 84);
            ResetLabel.Name = "ResetLabel";
            ResetLabel.Size = new Size(225, 29);
            ResetLabel.TabIndex = 2;
            ResetLabel.Text = "Enter Reset Password";
            // 
            // IDTextBox
            // 
            IDTextBox.BorderStyle = BorderStyle.FixedSingle;
            IDTextBox.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IDTextBox.Location = new Point(6, 51);
            IDTextBox.Name = "IDTextBox";
            IDTextBox.Size = new Size(289, 30);
            IDTextBox.TabIndex = 1;
            // 
            // YourIDLabel
            // 
            YourIDLabel.AutoSize = true;
            YourIDLabel.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            YourIDLabel.Location = new Point(6, 19);
            YourIDLabel.Name = "YourIDLabel";
            YourIDLabel.Size = new Size(151, 29);
            YourIDLabel.TabIndex = 0;
            YourIDLabel.Text = "Enter Your ID";
            // 
            // ResetPasswordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 349);
            Controls.Add(ResetPasswordBox);
            Controls.Add(ResetPasswordLabel);
            Name = "ResetPasswordForm";
            Text = "ResetPasswordForm";
            ResetPasswordBox.ResumeLayout(false);
            ResetPasswordBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ResetPasswordLabel;
        private GroupBox ResetPasswordBox;
        private Button ResetPasswordButton;
        private TextBox NewPasswordTextBox;
        private Label ResetLabel;
        private TextBox IDTextBox;
        private Label YourIDLabel;
        private Label label1;
        private TextBox ConfirmPasswordTextBox;
    }
}