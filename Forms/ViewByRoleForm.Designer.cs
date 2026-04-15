namespace CW
{
    partial class ViewByRoleForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox comboFilterRole;
        private DataGridView dataGridView1;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblSelectRole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSelectRole = new Label();
            comboFilterRole = new ComboBox();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblSelectRole
            // 
            lblSelectRole.AutoSize = true;
            lblSelectRole.Location = new Point(12, 15);
            lblSelectRole.Name = "lblSelectRole";
            lblSelectRole.Size = new Size(101, 25);
            lblSelectRole.TabIndex = 0;
            lblSelectRole.Text = "Select Role:";
            // 
            // comboFilterRole
            // 
            comboFilterRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFilterRole.FormattingEnabled = true;
            comboFilterRole.Location = new Point(130, 12);
            comboFilterRole.Name = "comboFilterRole";
            comboFilterRole.Size = new Size(150, 33);
            comboFilterRole.TabIndex = 1;
            comboFilterRole.SelectedIndexChanged += comboFilterRole_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 60);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(760, 350);
            dataGridView1.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Location = new Point(12, 430);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(672, 430);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 30);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ViewByRoleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 481);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(comboFilterRole);
            Controls.Add(lblSelectRole);
            Name = "ViewByRoleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View Records by Role";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}