namespace CW
{
    partial class AddEditRecordForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblName = new Label();
            lblTelephone = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtTelephone = new TextBox();
            comboRole = new ComboBox();
            panelTeacher = new Panel();
            txtSubject2 = new TextBox();
            txtSubject1 = new TextBox();
            lblSubject2 = new Label();
            lblSubject1 = new Label();
            txtSalaryTeacher = new TextBox();
            lblSalaryTeacher = new Label();
            panelAdmin = new Panel();
            txtWorkingHours = new TextBox();
            comboEmployment = new ComboBox();
            txtSalaryAdmin = new TextBox();
            lblWorkingHours = new Label();
            lblEmployment = new Label();
            lblSalaryAdmin = new Label();
            panelStudent = new Panel();
            txtSubj3 = new TextBox();
            txtSubj2 = new TextBox();
            txtSubj1 = new TextBox();
            lblSubj3 = new Label();
            lblSubj2 = new Label();
            lblSubj1 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            panelTeacher.SuspendLayout();
            panelAdmin.SuspendLayout();
            panelStudent.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(68, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Name: ";
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(20, 60);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(96, 25);
            lblTelephone.TabIndex = 1;
            lblTelephone.Text = "Telephone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 100);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 140);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(50, 25);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role:";
            // 
            // txtName
            // 
            txtName.Location = new Point(120, 17);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 31);
            txtName.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 97);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 31);
            txtEmail.TabIndex = 5;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(122, 60);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(250, 31);
            txtTelephone.TabIndex = 6;
            // 
            // comboRole
            // 
            comboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRole.FormattingEnabled = true;
            comboRole.Items.AddRange(new object[] { "Teacher", "Admin", "Student" });
            comboRole.Location = new Point(121, 138);
            comboRole.Name = "comboRole";
            comboRole.Size = new Size(120, 33);
            comboRole.TabIndex = 8;
            comboRole.SelectedIndexChanged += comboRole_SelectedIndexChanged;
            // 
            // panelTeacher
            // 
            panelTeacher.Controls.Add(txtSubject2);
            panelTeacher.Controls.Add(txtSubject1);
            panelTeacher.Controls.Add(lblSubject2);
            panelTeacher.Controls.Add(lblSubject1);
            panelTeacher.Controls.Add(txtSalaryTeacher);
            panelTeacher.Controls.Add(lblSalaryTeacher);
            panelTeacher.Location = new Point(22, 206);
            panelTeacher.Name = "panelTeacher";
            panelTeacher.Size = new Size(400, 200);
            panelTeacher.TabIndex = 9;
            panelTeacher.Visible = false;
            // 
            // txtSubject2
            // 
            txtSubject2.Location = new Point(120, 92);
            txtSubject2.Name = "txtSubject2";
            txtSubject2.Size = new Size(150, 31);
            txtSubject2.TabIndex = 5;
            // 
            // txtSubject1
            // 
            txtSubject1.Location = new Point(120, 55);
            txtSubject1.Name = "txtSubject1";
            txtSubject1.Size = new Size(150, 31);
            txtSubject1.TabIndex = 4;
            // 
            // lblSubject2
            // 
            lblSubject2.AutoSize = true;
            lblSubject2.Location = new Point(10, 95);
            lblSubject2.Name = "lblSubject2";
            lblSubject2.Size = new Size(89, 25);
            lblSubject2.TabIndex = 3;
            lblSubject2.Text = "Subject 2:";
            // 
            // lblSubject1
            // 
            lblSubject1.AutoSize = true;
            lblSubject1.Location = new Point(10, 55);
            lblSubject1.Name = "lblSubject1";
            lblSubject1.Size = new Size(89, 25);
            lblSubject1.TabIndex = 2;
            lblSubject1.Text = "Subject 1:";
            // 
            // txtSalaryTeacher
            // 
            txtSalaryTeacher.Location = new Point(120, 12);
            txtSalaryTeacher.Name = "txtSalaryTeacher";
            txtSalaryTeacher.Size = new Size(150, 31);
            txtSalaryTeacher.TabIndex = 1;
            // 
            // lblSalaryTeacher
            // 
            lblSalaryTeacher.AutoSize = true;
            lblSalaryTeacher.Location = new Point(10, 15);
            lblSalaryTeacher.Name = "lblSalaryTeacher";
            lblSalaryTeacher.Size = new Size(63, 25);
            lblSalaryTeacher.TabIndex = 0;
            lblSalaryTeacher.Text = "Salary:";
            // 
            // panelAdmin
            // 
            panelAdmin.Controls.Add(txtWorkingHours);
            panelAdmin.Controls.Add(comboEmployment);
            panelAdmin.Controls.Add(txtSalaryAdmin);
            panelAdmin.Controls.Add(lblWorkingHours);
            panelAdmin.Controls.Add(lblEmployment);
            panelAdmin.Controls.Add(lblSalaryAdmin);
            panelAdmin.Location = new Point(22, 206);
            panelAdmin.Name = "panelAdmin";
            panelAdmin.Size = new Size(400, 200);
            panelAdmin.TabIndex = 0;
            panelAdmin.Visible = false;
            // 
            // txtWorkingHours
            // 
            txtWorkingHours.Location = new Point(219, 109);
            txtWorkingHours.Name = "txtWorkingHours";
            txtWorkingHours.Size = new Size(150, 31);
            txtWorkingHours.TabIndex = 5;
            // 
            // comboEmployment
            // 
            comboEmployment.DropDownStyle = ComboBoxStyle.DropDownList;
            comboEmployment.FormattingEnabled = true;
            comboEmployment.Items.AddRange(new object[] { "Full time", "Part time" });
            comboEmployment.Location = new Point(186, 58);
            comboEmployment.Name = "comboEmployment";
            comboEmployment.Size = new Size(182, 33);
            comboEmployment.TabIndex = 4;
            // 
            // txtSalaryAdmin
            // 
            txtSalaryAdmin.Location = new Point(219, 18);
            txtSalaryAdmin.Name = "txtSalaryAdmin";
            txtSalaryAdmin.Size = new Size(150, 31);
            txtSalaryAdmin.TabIndex = 3;
            // 
            // lblWorkingHours
            // 
            lblWorkingHours.AutoSize = true;
            lblWorkingHours.Location = new Point(30, 108);
            lblWorkingHours.Name = "lblWorkingHours";
            lblWorkingHours.Size = new Size(186, 25);
            lblWorkingHours.TabIndex = 2;
            lblWorkingHours.Text = "Working Hours/Week:";
            // 
            // lblEmployment
            // 
            lblEmployment.AutoSize = true;
            lblEmployment.Location = new Point(25, 58);
            lblEmployment.Name = "lblEmployment";
            lblEmployment.Size = new Size(159, 25);
            lblEmployment.TabIndex = 1;
            lblEmployment.Text = "Employment Type:";
            // 
            // lblSalaryAdmin
            // 
            lblSalaryAdmin.AutoSize = true;
            lblSalaryAdmin.Location = new Point(30, 20);
            lblSalaryAdmin.Name = "lblSalaryAdmin";
            lblSalaryAdmin.Size = new Size(68, 25);
            lblSalaryAdmin.TabIndex = 0;
            lblSalaryAdmin.Text = "Salary: ";
            // 
            // panelStudent
            // 
            panelStudent.Controls.Add(txtSubj3);
            panelStudent.Controls.Add(txtSubj2);
            panelStudent.Controls.Add(txtSubj1);
            panelStudent.Controls.Add(lblSubj3);
            panelStudent.Controls.Add(lblSubj2);
            panelStudent.Controls.Add(lblSubj1);
            panelStudent.Location = new Point(22, 206);
            panelStudent.Name = "panelStudent";
            panelStudent.Size = new Size(400, 200);
            panelStudent.TabIndex = 6;
            panelStudent.Visible = false;
            // 
            // txtSubj3
            // 
            txtSubj3.Location = new Point(178, 135);
            txtSubj3.Name = "txtSubj3";
            txtSubj3.Size = new Size(150, 31);
            txtSubj3.TabIndex = 5;
            // 
            // txtSubj2
            // 
            txtSubj2.Location = new Point(182, 78);
            txtSubj2.Name = "txtSubj2";
            txtSubj2.Size = new Size(150, 31);
            txtSubj2.TabIndex = 4;
            // 
            // txtSubj1
            // 
            txtSubj1.Location = new Point(182, 18);
            txtSubj1.Name = "txtSubj1";
            txtSubj1.Size = new Size(150, 31);
            txtSubj1.TabIndex = 3;
            // 
            // lblSubj3
            // 
            lblSubj3.AutoSize = true;
            lblSubj3.Location = new Point(22, 135);
            lblSubj3.Name = "lblSubj3";
            lblSubj3.Size = new Size(89, 25);
            lblSubj3.TabIndex = 2;
            lblSubj3.Text = "Subject 3:";
            // 
            // lblSubj2
            // 
            lblSubj2.AutoSize = true;
            lblSubj2.Location = new Point(22, 78);
            lblSubj2.Name = "lblSubj2";
            lblSubj2.Size = new Size(89, 25);
            lblSubj2.TabIndex = 1;
            lblSubj2.Text = "Subject 2:";
            // 
            // lblSubj1
            // 
            lblSubj1.AutoSize = true;
            lblSubj1.Location = new Point(23, 22);
            lblSubj1.Name = "lblSubj1";
            lblSubj1.Size = new Size(89, 25);
            lblSubj1.TabIndex = 0;
            lblSubj1.Text = "Subject 1:";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(192, 255, 192);
            btnSave.Location = new Point(258, 420);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 30);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.Location = new Point(354, 420);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 30);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddEditRecordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 470);
            Controls.Add(panelAdmin);
            Controls.Add(panelStudent);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(panelTeacher);
            Controls.Add(comboRole);
            Controls.Add(txtTelephone);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(lblRole);
            Controls.Add(lblEmail);
            Controls.Add(lblTelephone);
            Controls.Add(lblName);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEditRecordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add/Edit Record";
            panelTeacher.ResumeLayout(false);
            panelTeacher.PerformLayout();
            panelAdmin.ResumeLayout(false);
            panelAdmin.PerformLayout();
            panelStudent.ResumeLayout(false);
            panelStudent.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblTelephone;
        private Label lblEmail;
        private Label lblRole;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private ComboBox comboRole;
        private Panel panelTeacher;
        private Panel panelAdmin;
        private TextBox txtSubject2;
        private TextBox txtSubject1;
        private Label lblSubject2;
        private Label lblSubject1;
        private TextBox txtSalaryTeacher;
        private Label lblSalaryTeacher;
        private Label lblWorkingHours;
        private Label lblEmployment;
        private Label lblSalaryAdmin;
        private ComboBox comboEmployment;
        private TextBox txtSalaryAdmin;
        private TextBox txtWorkingHours;
        private Panel panelStudent;
        private TextBox txtSubj3;
        private TextBox txtSubj2;
        private TextBox txtSubj1;
        private Label lblSubj3;
        private Label lblSubj2;
        private Label lblSubj1;
        private Button btnSave;
        private Button btnCancel;
    }
}