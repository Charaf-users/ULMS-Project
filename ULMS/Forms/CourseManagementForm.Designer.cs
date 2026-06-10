using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class CourseManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.TextBox txtCourseCode, txtCourseName, txtCredits, txtCapacity, txtSearch;
        private System.Windows.Forms.ComboBox cmbDepartment, cmbProfessor;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnArchive, btnClear, btnSearch;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label lblTotalCourses, lblTitle;
        private System.Windows.Forms.Label lblValidationMessage;
        private System.Windows.Forms.Label lblCode, lblName, lblCredits, lblCapacity, lblDept, lblProfessor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statsPanel = new System.Windows.Forms.Panel();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.txtCourseName = new System.Windows.Forms.TextBox();
            this.txtCredits = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.cmbProfessor = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblValidationMessage = new System.Windows.Forms.Label();
            this.lblTotalCourses = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCredits = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblProfessor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.SuspendLayout();

            // statsPanel
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.Controls.Add(this.lblTotalCourses);
            this.statsPanel.Location = new System.Drawing.Point(20, 20);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Size = new System.Drawing.Size(1160, 80);
            this.statsPanel.TabIndex = 0;

            this.lblTotalCourses.AutoSize = true;
            this.lblTotalCourses.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalCourses.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTotalCourses.Location = new System.Drawing.Point(30, 28);
            this.lblTotalCourses.Name = "lblTotalCourses";
            this.lblTotalCourses.Size = new System.Drawing.Size(153, 25);
            this.lblTotalCourses.TabIndex = 0;
            this.lblTotalCourses.Text = "Total Courses: 0";

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTitle.Location = new System.Drawing.Point(40, 115);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Course Information";

            // Row 1
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(40, 155);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(75, 15);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Course Code:";
            this.txtCourseCode.Location = new System.Drawing.Point(40, 173);
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(150, 23);
            this.txtCourseCode.TabIndex = 3;

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(210, 155);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(78, 15);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Course Name:";
            this.txtCourseName.Location = new System.Drawing.Point(210, 173);
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new System.Drawing.Size(220, 23);
            this.txtCourseName.TabIndex = 5;

            this.lblCredits.AutoSize = true;
            this.lblCredits.Location = new System.Drawing.Point(450, 155);
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Size = new System.Drawing.Size(47, 15);
            this.lblCredits.TabIndex = 6;
            this.lblCredits.Text = "Credits:";
            this.txtCredits.Location = new System.Drawing.Point(450, 173);
            this.txtCredits.Name = "txtCredits";
            this.txtCredits.Size = new System.Drawing.Size(80, 23);
            this.txtCredits.TabIndex = 7;

            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(550, 155);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(56, 15);
            this.lblCapacity.TabIndex = 8;
            this.lblCapacity.Text = "Capacity:";
            this.txtCapacity.Location = new System.Drawing.Point(550, 173);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(100, 23);
            this.txtCapacity.TabIndex = 9;

            // Row 2
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(40, 210);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(73, 15);
            this.lblDept.TabIndex = 10;
            this.lblDept.Text = "Department:";
            this.cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDepartment.Location = new System.Drawing.Point(40, 228);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(200, 23);
            this.cmbDepartment.TabIndex = 11;

            this.lblProfessor.AutoSize = true;
            this.lblProfessor.Location = new System.Drawing.Point(260, 210);
            this.lblProfessor.Name = "lblProfessor";
            this.lblProfessor.Size = new System.Drawing.Size(63, 15);
            this.lblProfessor.TabIndex = 12;
            this.lblProfessor.Text = "Professor:";
            this.cmbProfessor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbProfessor.Location = new System.Drawing.Point(260, 228);
            this.cmbProfessor.Name = "cmbProfessor";
            this.cmbProfessor.Size = new System.Drawing.Size(220, 23);
            this.cmbProfessor.TabIndex = 13;

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(40, 270);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 38);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add Course";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(160, 270);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 38);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);

            this.btnArchive.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnArchive.FlatStyle = FlatStyle.Flat;
            this.btnArchive.ForeColor = System.Drawing.Color.White;
            this.btnArchive.Location = new System.Drawing.Point(270, 270);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(100, 38);
            this.btnArchive.TabIndex = 16;
            this.btnArchive.Text = "Archive";
            this.btnArchive.UseVisualStyleBackColor = false;
            this.btnArchive.Click += new System.EventHandler(this.BtnArchive_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(380, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 38);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // Validation
            this.lblValidationMessage.ForeColor = System.Drawing.Color.Red;
            this.lblValidationMessage.Location = new System.Drawing.Point(40, 320);
            this.lblValidationMessage.Name = "lblValidationMessage";
            this.lblValidationMessage.Size = new System.Drawing.Size(600, 25);
            this.lblValidationMessage.TabIndex = 18;

            // Search
            this.txtSearch.Location = new System.Drawing.Point(140, 360);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.TabIndex = 19;
            this.txtSearch.Text = "Search by course code or name...";

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(450, 358);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.TabIndex = 20;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            // DataGridView
            this.dgvCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvCourses.Location = new System.Drawing.Point(20, 405);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.RowHeadersVisible = false;
            this.dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(1160, 310);
            this.dgvCourses.TabIndex = 21;
            this.dgvCourses.CellClick += new DataGridViewCellEventHandler(this.DgvCourses_CellClick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblValidationMessage);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnArchive);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbProfessor);
            this.Controls.Add(this.lblProfessor);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.lblDept);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.lblCapacity);
            this.Controls.Add(this.txtCredits);
            this.Controls.Add(this.lblCredits);
            this.Controls.Add(this.txtCourseName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtCourseCode);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvCourses);
            this.Controls.Add(this.statsPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "CourseManagementForm";
            this.Text = "Course Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}