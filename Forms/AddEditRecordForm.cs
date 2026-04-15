using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CW.Models;

namespace CW
{
    public partial class AddEditRecordForm : Form
    {
        private SystemManager manager;
        private Person editingPerson;

        public AddEditRecordForm(SystemManager mgr, Person personToEdit)
        {
            InitializeComponent();
            manager = mgr;
            editingPerson = personToEdit;

            if (comboRole.Items.Count == 0)
                comboRole.Items.AddRange(new string[] { "Teacher", "Admin", "Student" });

            if (editingPerson != null)
                LoadPersonData();
        }

        private void LoadPersonData()
        {
            txtName.Text = editingPerson.Name;
            txtTelephone.Text = editingPerson.Telephone;
            txtEmail.Text = editingPerson.Email;
            comboRole.SelectedItem = editingPerson.Role;
            comboRole.Enabled = false;

            if (editingPerson is Teacher t)
            {
                panelTeacher.Visible = true;
                txtSalaryTeacher.Text = t.Salary.ToString();
                if (t.Subjects.Count >= 2)
                {
                    txtSubject1.Text = t.Subjects[0];
                    txtSubject2.Text = t.Subjects[1];
                }
            }
            else if (editingPerson is Admin a)
            {
                panelAdmin.Visible = true;
                txtSalaryAdmin.Text = a.Salary.ToString();
                comboEmployment.SelectedItem = a.IsFullTime ? "Full time" : "Part time";
                txtWorkingHours.Text = a.WorkingHours.ToString();
            }
            else if (editingPerson is Student s)
            {
                panelStudent.Visible = true;
                if (s.Subjects.Count >= 3)
                {
                    txtSubj1.Text = s.Subjects[0];
                    txtSubj2.Text = s.Subjects[1];
                    txtSubj3.Text = s.Subjects[2];
                }
            }
        }

        private void comboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelTeacher.Visible = false;
            panelAdmin.Visible = false;
            panelStudent.Visible = false;

            string selected = comboRole.SelectedItem?.ToString();
            if (selected == "Teacher") panelTeacher.Visible = true;
            else if (selected == "Admin") panelAdmin.Visible = true;
            else if (selected == "Student") panelStudent.Visible = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                comboRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error");
                return;
            }

            Person newPerson = null;
            string role = comboRole.SelectedItem.ToString();

            try
            {
                switch (role)
                {
                    case "Teacher":
                        if (!double.TryParse(txtSalaryTeacher.Text, out double salaryT))
                        { MessageBox.Show("Invalid salary."); return; }
                        if (string.IsNullOrWhiteSpace(txtSubject1.Text) || string.IsNullOrWhiteSpace(txtSubject2.Text))
                        { MessageBox.Show("Teacher requires two subjects."); return; }
                        newPerson = new Teacher(txtName.Text.Trim(), txtTelephone.Text.Trim(), txtEmail.Text.Trim(), salaryT,
                            new List<string> { txtSubject1.Text.Trim(), txtSubject2.Text.Trim() });
                        break;

                    case "Admin":
                        if (!double.TryParse(txtSalaryAdmin.Text, out double salaryA))
                        { MessageBox.Show("Invalid salary."); return; }
                        if (comboEmployment.SelectedItem == null)
                        { MessageBox.Show("Select employment type."); return; }
                        if (!int.TryParse(txtWorkingHours.Text, out int hours))
                        { MessageBox.Show("Invalid working hours."); return; }
                        bool fullTime = comboEmployment.SelectedItem.ToString() == "Full time";
                        newPerson = new Admin(txtName.Text.Trim(), txtTelephone.Text.Trim(), txtEmail.Text.Trim(), salaryA, fullTime, hours);
                        break;

                    case "Student":
                        if (string.IsNullOrWhiteSpace(txtSubj1.Text) || string.IsNullOrWhiteSpace(txtSubj2.Text) || string.IsNullOrWhiteSpace(txtSubj3.Text))
                        { MessageBox.Show("Student requires three subjects."); return; }
                        newPerson = new Student(txtName.Text.Trim(), txtTelephone.Text.Trim(), txtEmail.Text.Trim(),
                            new List<string> { txtSubj1.Text.Trim(), txtSubj2.Text.Trim(), txtSubj3.Text.Trim() });
                        break;
                }

                if (editingPerson == null)
                    manager.AddRecord(newPerson);
                else
                    manager.EditRecord(editingPerson.Id, newPerson);

                MessageBox.Show(editingPerson == null ? "Record added successfully." : "Record updated successfully.", "Success");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}