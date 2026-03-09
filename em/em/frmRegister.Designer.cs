namespace em
{
    partial class frmRegister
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            button1 = new Button();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(141, 46);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(127, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(141, 75);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(127, 23);
            txtPassword.TabIndex = 1;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(141, 104);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.PlaceholderText = "Firstname";
            txtFirstname.Size = new Size(127, 23);
            txtFirstname.TabIndex = 2;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(141, 133);
            txtLastname.Name = "txtLastname";
            txtLastname.PlaceholderText = "Lastname";
            txtLastname.Size = new Size(127, 23);
            txtLastname.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(139, 215);
            button1.Name = "button1";
            button1.Size = new Size(124, 23);
            button1.TabIndex = 5;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "Choose Course", "HM", "BSOA", "ACT" });
            cmbCourse.Location = new Point(142, 162);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(121, 23);
            cmbCourse.TabIndex = 6;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Items.AddRange(new object[] { "Choose Section", "ACT 1E" });
            cmbSection.Location = new Point(141, 191);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(121, 23);
            cmbSection.TabIndex = 7;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 351);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(button1);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "frmRegister";
            Text = "frmRegister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private Button button1;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
    }
}