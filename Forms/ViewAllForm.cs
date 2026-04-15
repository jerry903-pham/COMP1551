using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CW.Models;

namespace CW
{
    /// <summary>
    /// Form to display all records in a DataGridView.
    /// Allows editing and deleting selected records.
    /// </summary>
    public partial class ViewAllForm : Form
    {
        private SystemManager manager;

        public ViewAllForm(SystemManager mgr)
        {
            InitializeComponent();
            manager = mgr;
            RefreshGrid();
        }

        /// <summary>
        /// Refreshes the DataGridView with all records from the manager.
        /// </summary>
        private void RefreshGrid()
        {
            List<Person> all = manager.GetAllRecords();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = all;

            // Format the grid columns for better display
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Name"].HeaderText = "Name";
                dataGridView1.Columns["Telephone"].HeaderText = "Telephone";
                dataGridView1.Columns["Email"].HeaderText = "Email";
                dataGridView1.Columns["Role"].HeaderText = "Role";

                // Hide the Subjects/Salary/etc. columns if they appear – they are not in Person base
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Name != "Id" && col.Name != "Name" && col.Name != "Telephone" &&
                        col.Name != "Email" && col.Name != "Role")
                        col.Visible = false;
                }
            }
        }

        /// <summary>
        /// Handles Edit button click – opens AddEditRecordForm for the selected record.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to edit.", "No Selection");
                return;
            }

            // Get the selected Person object
            Person selected = dataGridView1.SelectedRows[0].DataBoundItem as Person;
            if (selected == null) return;

            // Open the Add/Edit form in edit mode
            AddEditRecordForm editForm = new AddEditRecordForm(manager, selected);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshGrid(); // Refresh to show changes
            }
        }

        /// <summary>
        /// Handles Delete button click – removes the selected record after confirmation.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "No Selection");
                return;
            }

            Person selected = dataGridView1.SelectedRows[0].DataBoundItem as Person;
            if (selected == null) return;

            DialogResult result = MessageBox.Show($"Delete {selected.Name} (ID: {selected.Id})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                bool deleted = manager.DeleteRecord(selected.Id);
                if (deleted)
                {
                    MessageBox.Show("Record deleted.", "Success");
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("Delete failed.", "Error");
                }
            }
        }

        /// <summary>
        /// Handles Refresh button click – reloads the grid.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        /// <summary>
        /// Handles Close button click.
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}