using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class StudentManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TextBox txtFirstName, txtLastName, txtEmail, txtNIN, txtUsername, txtPassword, txtSearch;
        private System.Windows.Forms.ComboBox cmbDepartment, cmbStatus;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnResetPassword, btnClear, btnSearch;
        private System.Windows.Forms.Panel formPanel;
        private System.Windows.Forms.Label lblValidationMessage, lblTitle;
        private System.Windows.Forms.Label lblFirstName, lblLastName, lblEmail, lblNIN, lblUsername, lblPassword, lblDept, lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.formPanel = new System.Windows.Forms.Panel();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNIN = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblValidationMessage = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNIN = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // formPanel
            this.formPanel.BackColor = System.Drawing.Color.White;
            this.formPanel.Location = new System.Drawing.Point(20, 20);
            this.formPanel.Name = "formPanel";
            this.formPanel.Size = new System.Drawing.Size(1160, 280);
            this.formPanel.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTitle.Location = new System.Drawing.Point(40, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Student Information";

            // Row 1
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(40, 60);
            this.lblFirstName.Text = "First Name:";
            this.txtFirstName.Location = new System.Drawing.Point(40, 80);
            this.txtFirstName.Size = new System.Drawing.Size(180, 23);

            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(240, 60);
            this.lblLastName.Text = "Last Name:";
            this.txtLastName.Location = new System.Drawing.Point(240, 80);
            this.txtLastName.Size = new System.Drawing.Size(180, 23);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(440, 60);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(440, 80);
            this.txtEmail.Size = new System.Drawing.Size(220, 23);

            this.lblNIN.AutoSize = true;
            this.lblNIN.Location = new System.Drawing.Point(680, 60);
            this.lblNIN.Text = "NIN:";
            this.txtNIN.Location = new System.Drawing.Point(680, 80);
            this.txtNIN.Size = new System.Drawing.Size(180, 23);

            // Row 2
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(40, 120);
            this.lblUsername.Text = "Username:";
            this.txtUsername.Location = new System.Drawing.Point(40, 140);
            this.txtUsername.Size = new System.Drawing.Size(180, 23);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(240, 120);
            this.lblPassword.Text = "Password:";
            this.txtPassword.Location = new System.Drawing.Point(240, 140);
            this.txtPassword.Size = new System.Drawing.Size(180, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(440, 120);
            this.lblDept.Text = "Department:";
            this.cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDepartment.Items.AddRange(new object[] { "Computer Science", "Engineering", "Business", "Mathematics" });
            this.cmbDepartment.Location = new System.Drawing.Point(440, 140);
            this.cmbDepartment.Size = new System.Drawing.Size(200, 23);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(680, 120);
            this.lblStatus.Text = "Status:";
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Graduated" });
            this.cmbStatus.Location = new System.Drawing.Point(680, 140);
            this.cmbStatus.Size = new System.Drawing.Size(140, 23);

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(40, 190);
            this.btnAdd.Size = new System.Drawing.Size(110, 38);
            this.btnAdd.Text = "Add Student";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(160, 190);
            this.btnUpdate.Size = new System.Drawing.Size(100, 38);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(270, 190);
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.btnResetPassword.BackColor = System.Drawing.Color.FromArgb(237, 108, 2);
            this.btnResetPassword.FlatStyle = FlatStyle.Flat;
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(380, 190);
            this.btnResetPassword.Size = new System.Drawing.Size(120, 38);
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.Click += new System.EventHandler(this.BtnResetPassword_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(510, 190);
            this.btnClear.Size = new System.Drawing.Size(110, 38);
            this.btnClear.Text = "Clear Form";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            this.lblValidationMessage.ForeColor = System.Drawing.Color.Red;
            this.lblValidationMessage.Location = new System.Drawing.Point(40, 240);
            this.lblValidationMessage.Size = new System.Drawing.Size(600, 25);

            // Search
            this.txtSearch.Location = new System.Drawing.Point(140, 315);
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.Text = "Search...";

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(450, 313);
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            // DataGridView
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.Location = new System.Drawing.Point(20, 360);
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(1160, 350);
            this.dgvStudents.CellClick += new DataGridViewCellEventHandler(this.DgvStudents_CellClick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblValidationMessage);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnResetPassword);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.lblDept);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtNIN);
            this.Controls.Add(this.lblNIN);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.formPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "StudentManagementForm";
            this.Text = "Student Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}