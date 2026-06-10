using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class DepartmentManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvDepartments;
        private System.Windows.Forms.TextBox txtDeptCode, txtDeptName, txtSearch;
        private System.Windows.Forms.ComboBox cmbHeadProfessor;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label lblTotalDepartments, lblTitle;
        private System.Windows.Forms.Label lblValidationMessage;
        private System.Windows.Forms.Label lblCode, lblName, lblHeadProfessor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statsPanel = new System.Windows.Forms.Panel();
            this.dgvDepartments = new System.Windows.Forms.DataGridView();
            this.txtDeptCode = new System.Windows.Forms.TextBox();
            this.txtDeptName = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbHeadProfessor = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblValidationMessage = new System.Windows.Forms.Label();
            this.lblTotalDepartments = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblHeadProfessor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepartments)).BeginInit();
            this.SuspendLayout();

            // statsPanel
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.Controls.Add(this.lblTotalDepartments);
            this.statsPanel.Location = new System.Drawing.Point(20, 20);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Size = new System.Drawing.Size(1160, 80);
            this.statsPanel.TabIndex = 0;

            this.lblTotalDepartments.AutoSize = true;
            this.lblTotalDepartments.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalDepartments.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTotalDepartments.Location = new System.Drawing.Point(30, 28);
            this.lblTotalDepartments.Name = "lblTotalDepartments";
            this.lblTotalDepartments.Size = new System.Drawing.Size(182, 25);
            this.lblTotalDepartments.TabIndex = 0;
            this.lblTotalDepartments.Text = "Total Departments: 0";

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTitle.Location = new System.Drawing.Point(40, 115);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Department Information";

            // Row 1
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(40, 155);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(100, 15);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Department Code:";
            this.txtDeptCode.Location = new System.Drawing.Point(40, 173);
            this.txtDeptCode.Name = "txtDeptCode";
            this.txtDeptCode.Size = new System.Drawing.Size(150, 23);
            this.txtDeptCode.TabIndex = 3;

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(220, 155);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(103, 15);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Department Name:";
            this.txtDeptName.Location = new System.Drawing.Point(220, 173);
            this.txtDeptName.Name = "txtDeptName";
            this.txtDeptName.Size = new System.Drawing.Size(250, 23);
            this.txtDeptName.TabIndex = 5;

            this.lblHeadProfessor.AutoSize = true;
            this.lblHeadProfessor.Location = new System.Drawing.Point(500, 155);
            this.lblHeadProfessor.Name = "lblHeadProfessor";
            this.lblHeadProfessor.Size = new System.Drawing.Size(91, 15);
            this.lblHeadProfessor.TabIndex = 6;
            this.lblHeadProfessor.Text = "Head Professor:";
            this.cmbHeadProfessor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHeadProfessor.Location = new System.Drawing.Point(500, 173);
            this.cmbHeadProfessor.Name = "cmbHeadProfessor";
            this.cmbHeadProfessor.Size = new System.Drawing.Size(200, 23);
            this.cmbHeadProfessor.TabIndex = 7;

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(40, 220);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 38);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add Dept";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(160, 220);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 38);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(270, 220);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Disable";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(380, 220);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 38);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // Validation
            this.lblValidationMessage.ForeColor = System.Drawing.Color.Red;
            this.lblValidationMessage.Location = new System.Drawing.Point(40, 275);
            this.lblValidationMessage.Name = "lblValidationMessage";
            this.lblValidationMessage.Size = new System.Drawing.Size(600, 25);
            this.lblValidationMessage.TabIndex = 12;

            // Search
            this.txtSearch.Location = new System.Drawing.Point(140, 315);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.TabIndex = 13;
            this.txtSearch.Text = "Search by department code or name...";

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(450, 313);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            // DataGridView
            this.dgvDepartments.BackgroundColor = System.Drawing.Color.White;
            this.dgvDepartments.Location = new System.Drawing.Point(20, 360);
            this.dgvDepartments.Name = "dgvDepartments";
            this.dgvDepartments.RowHeadersVisible = false;
            this.dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDepartments.Size = new System.Drawing.Size(1160, 350);
            this.dgvDepartments.TabIndex = 15;
            this.dgvDepartments.CellClick += new DataGridViewCellEventHandler(this.DgvDepartments_CellClick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblValidationMessage);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbHeadProfessor);
            this.Controls.Add(this.lblHeadProfessor);
            this.Controls.Add(this.txtDeptName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtDeptCode);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvDepartments);
            this.Controls.Add(this.statsPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DepartmentManagementForm";
            this.Text = "Department Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepartments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}