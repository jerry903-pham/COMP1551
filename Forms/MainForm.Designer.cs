namespace CW
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            recordsToolStripMenuItem = new ToolStripMenuItem();
            addRecordToolStripMenuItem = new ToolStripMenuItem();
            viewAllRecordsToolStripMenuItem = new ToolStripMenuItem();
            viewByRoleToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolStripStatusLabel = new StatusStrip();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, recordsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(778, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // recordsToolStripMenuItem
            // 
            recordsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addRecordToolStripMenuItem, viewAllRecordsToolStripMenuItem, viewByRoleToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            recordsToolStripMenuItem.Name = "recordsToolStripMenuItem";
            recordsToolStripMenuItem.Size = new Size(91, 29);
            recordsToolStripMenuItem.Text = "Records";
            // 
            // addRecordToolStripMenuItem
            // 
            addRecordToolStripMenuItem.Name = "addRecordToolStripMenuItem";
            addRecordToolStripMenuItem.Size = new Size(283, 34);
            addRecordToolStripMenuItem.Text = "Add New Record";
            addRecordToolStripMenuItem.Click += addRecordToolStripMenuItem_Click;
            // 
            // viewAllRecordsToolStripMenuItem
            // 
            viewAllRecordsToolStripMenuItem.Name = "viewAllRecordsToolStripMenuItem";
            viewAllRecordsToolStripMenuItem.Size = new Size(283, 34);
            viewAllRecordsToolStripMenuItem.Text = "View All Records";
            viewAllRecordsToolStripMenuItem.Click += viewAllRecordsToolStripMenuItem_Click;
            // 
            // viewByRoleToolStripMenuItem
            // 
            viewByRoleToolStripMenuItem.Name = "viewByRoleToolStripMenuItem";
            viewByRoleToolStripMenuItem.Size = new Size(283, 34);
            viewByRoleToolStripMenuItem.Text = "View Records by Role";
            viewByRoleToolStripMenuItem.Click += viewByRoleToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(280, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(283, 34);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(65, 29);
            helpToolStripMenuItem.Text = "Help";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.ImageScalingSize = new Size(24, 24);
            toolStripStatusLabel.Location = new Point(0, 516);
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(778, 28);
            toolStripStatusLabel.TabIndex = 1;
            toolStripStatusLabel.Text = "statusStrip1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 544);
            Controls.Add(toolStripStatusLabel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Education Centre Record System";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem recordsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem addRecordToolStripMenuItem;
        private ToolStripMenuItem viewAllRecordsToolStripMenuItem;
        private ToolStripMenuItem viewByRoleToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private StatusStrip toolStripStatusLabel;
    }
}