using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class AssignmentManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAssignments;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.TextBox txtTitle, txtDescription, txtMaxMarks, txtSearch;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.CheckBox chkPublished;
        private System.Windows.Forms.Button btnCreate, btnUpdate, btnDelete, btnPublish, btnClear, btnSearch;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label lblTotalAssignments, lblTitle;
        private System.Windows.Forms.Label lblValidationMessage;
        private System.Windows.Forms.Label lblCourse, lblTitleLabel, lblDescription, lblMaxMarks, lblDueDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statsPanel = new System.Windows.Forms.Panel();
            this.dgvAssignments = new System.Windows.Forms.DataGridView();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtMaxMarks = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.chkPublished = new System.Windows.Forms.CheckBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPublish = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblValidationMessage = new System.Windows.Forms.Label();
            this.lblTotalAssignments = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblTitleLabel = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblMaxMarks = new System.Windows.Forms.Label();
            this.lblDueDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).BeginInit();
            this.SuspendLayout();

            // statsPanel
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.Controls.Add(this.lblTotalAssignments);
            this.statsPanel.Location = new System.Drawing.Point(20, 20);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Size = new System.Drawing.Size(1160, 80);
            this.statsPanel.TabIndex = 0;

            this.lblTotalAssignments.AutoSize = true;
            this.lblTotalAssignments.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalAssignments.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTotalAssignments.Location = new System.Drawing.Point(30, 28);
            this.lblTotalAssignments.Name = "lblTotalAssignments";
            this.lblTotalAssignments.Size = new System.Drawing.Size(183, 25);
            this.lblTotalAssignments.TabIndex = 0;
            this.lblTotalAssignments.Text = "Total Assignments: 0";

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTitle.Location = new System.Drawing.Point(40, 115);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Assignment Information";

            // Row 1
            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(40, 155);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(46, 15);
            this.lblCourse.TabIndex = 2;
            this.lblCourse.Text = "Course:";
            this.cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCourse.Location = new System.Drawing.Point(40, 173);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(250, 23);
            this.cmbCourse.TabIndex = 3;

            this.lblTitleLabel.AutoSize = true;
            this.lblTitleLabel.Location = new System.Drawing.Point(310, 155);
            this.lblTitleLabel.Name = "lblTitleLabel";
            this.lblTitleLabel.Size = new System.Drawing.Size(32, 15);
            this.lblTitleLabel.TabIndex = 4;
            this.lblTitleLabel.Text = "Title:";
            this.txtTitle.Location = new System.Drawing.Point(310, 173);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(300, 23);
            this.txtTitle.TabIndex = 5;

            this.lblMaxMarks.AutoSize = true;
            this.lblMaxMarks.Location = new System.Drawing.Point(630, 155);
            this.lblMaxMarks.Name = "lblMaxMarks";
            this.lblMaxMarks.Size = new System.Drawing.Size(65, 15);
            this.lblMaxMarks.TabIndex = 6;
            this.lblMaxMarks.Text = "Max Marks:";
            this.txtMaxMarks.Location = new System.Drawing.Point(630, 173);
            this.txtMaxMarks.Name = "txtMaxMarks";
            this.txtMaxMarks.Size = new System.Drawing.Size(100, 23);
            this.txtMaxMarks.TabIndex = 7;

            // Row 2
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(40, 210);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(70, 15);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Description:";
            this.txtDescription.Location = new System.Drawing.Point(40, 228);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(500, 60);
            this.txtDescription.TabIndex = 9;

            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Location = new System.Drawing.Point(560, 210);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(59, 15);
            this.lblDueDate.TabIndex = 10;
            this.lblDueDate.Text = "Due Date:";
            this.dtpDueDate.Format = DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(560, 228);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(150, 23);
            this.dtpDueDate.TabIndex = 11;

            this.chkPublished.Location = new System.Drawing.Point(560, 265);
            this.chkPublished.Name = "chkPublished";
            this.chkPublished.Size = new System.Drawing.Size(100, 24);
            this.chkPublished.TabIndex = 12;
            this.chkPublished.Text = "Published";

            // Buttons
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnCreate.FlatStyle = FlatStyle.Flat;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(40, 310);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 38);
            this.btnCreate.TabIndex = 13;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(150, 310);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 38);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(260, 310);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.btnPublish.BackColor = System.Drawing.Color.FromArgb(237, 108, 2);
            this.btnPublish.FlatStyle = FlatStyle.Flat;
            this.btnPublish.ForeColor = System.Drawing.Color.White;
            this.btnPublish.Location = new System.Drawing.Point(370, 310);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(100, 38);
            this.btnPublish.TabIndex = 16;
            this.btnPublish.Text = "Publish";
            this.btnPublish.UseVisualStyleBackColor = false;
            this.btnPublish.Click += new System.EventHandler(this.BtnPublish_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(480, 310);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 38);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // Validation
            this.lblValidationMessage.ForeColor = System.Drawing.Color.Red;
            this.lblValidationMessage.Location = new System.Drawing.Point(40, 360);
            this.lblValidationMessage.Name = "lblValidationMessage";
            this.lblValidationMessage.Size = new System.Drawing.Size(600, 25);
            this.lblValidationMessage.TabIndex = 18;

            // Search
            this.txtSearch.Location = new System.Drawing.Point(140, 400);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.TabIndex = 19;
            this.txtSearch.Text = "Search assignments...";

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(450, 398);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.TabIndex = 20;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            // DataGridView
            this.dgvAssignments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssignments.Location = new System.Drawing.Point(20, 445);
            this.dgvAssignments.Name = "dgvAssignments";
            this.dgvAssignments.RowHeadersVisible = false;
            this.dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssignments.Size = new System.Drawing.Size(1160, 270);
            this.dgvAssignments.TabIndex = 21;
            this.dgvAssignments.CellClick += new DataGridViewCellEventHandler(this.DgvAssignments_CellClick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblValidationMessage);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnPublish);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.chkPublished);
            this.Controls.Add(this.dtpDueDate);
            this.Controls.Add(this.lblDueDate);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtMaxMarks);
            this.Controls.Add(this.lblMaxMarks);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitleLabel);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvAssignments);
            this.Controls.Add(this.statsPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "AssignmentManagementForm";
            this.Text = "Assignment Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}