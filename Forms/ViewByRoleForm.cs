using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CW.Models;

namespace CW
{
    /// <summary>
    /// Form to view records filtered by selected role.
    /// </summary>
    public partial class ViewByRoleForm : Form
    {
        private SystemManager manager;

        public ViewByRoleForm(SystemManager mgr)
        {
            InitializeComponent();
            manager = mgr;

            // Populate role combo
            comboFilterRole.Items.AddRange(new string[] { "Teacher", "Admin", "Student" });
            comboFilterRole.SelectedIndex = 0;
        }

        /// <summary>
        /// Refreshes the grid based on selected role.
        /// </summary>
        private void RefreshGrid()
        {
            string role = comboFilterRole.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(role)) return;

            List<Person> filtered = manager.GetRecordsByRole(role);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered;

            // Format columns
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Name"].HeaderText = "Name";
                dataGridView1.Columns["Telephone"].HeaderText = "Telephone";
                dataGridView1.Columns["Email"].HeaderText = "Email";
                dataGridView1.Columns["Role"].HeaderText = "Role";

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Name != "Id" && col.Name != "Name" && col.Name != "Telephone" &&
                        col.Name != "Email" && col.Name != "Role")
                        col.Visible = false;
                }
            }
        }

        private void comboFilterRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}