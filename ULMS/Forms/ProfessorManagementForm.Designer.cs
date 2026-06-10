using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class ProfessorManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvProfessors;
        private System.Windows.Forms.TextBox txtFirstName, txtLastName, txtEmail, txtUsername, txtPassword, txtSearch;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnAssignCourse, btnClear, btnSearch;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label lblTotalProfessors, lblTitle;
        private System.Windows.Forms.Label lblValidationMessage;
        private System.Windows.Forms.Label lblFirstName, lblLastName, lblEmail, lblUsername, lblPassword, lblDept;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.statsPanel = new System.Windows.Forms.Panel();
            this.dgvProfessors = new System.Windows.Forms.DataGridView();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAssignCourse = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblValidationMessage = new System.Windows.Forms.Label();
            this.lblTotalProfessors = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfessors)).BeginInit();
            this.SuspendLayout();

            // statsPanel
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.Controls.Add(this.lblTotalProfessors);
            this.statsPanel.Location = new System.Drawing.Point(20, 20);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Size = new System.Drawing.Size(1160, 80);
            this.statsPanel.TabIndex = 0;

            this.lblTotalProfessors.AutoSize = true;
            this.lblTotalProfessors.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalProfessors.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTotalProfessors.Location = new System.Drawing.Point(30, 28);
            this.lblTotalProfessors.Name = "lblTotalProfessors";
            this.lblTotalProfessors.Size = new System.Drawing.Size(172, 25);
            this.lblTotalProfessors.TabIndex = 0;
            this.lblTotalProfessors.Text = "Total Professors: 0";

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.lblTitle.Location = new System.Drawing.Point(40, 115);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(190, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Professor Information";

            // Row 1
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(40, 155);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(64, 15);
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Text = "First Name:";
            this.txtFirstName.Location = new System.Drawing.Point(40, 173);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(180, 23);
            this.txtFirstName.TabIndex = 3;

            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(240, 155);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(63, 15);
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "Last Name:";
            this.txtLastName.Location = new System.Drawing.Point(240, 173);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(180, 23);
            this.txtLastName.TabIndex = 5;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(440, 155);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(440, 173);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(220, 23);
            this.txtEmail.TabIndex = 7;

            // Row 2
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(40, 210);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 15);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "Username:";
            this.txtUsername.Location = new System.Drawing.Point(40, 228);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 23);
            this.txtUsername.TabIndex = 9;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(240, 210);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(60, 15);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password:";
            this.txtPassword.Location = new System.Drawing.Point(240, 228);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(180, 23);
            this.txtPassword.TabIndex = 11;
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(440, 210);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(73, 15);
            this.lblDept.TabIndex = 12;
            this.lblDept.Text = "Department:";
            this.cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDepartment.Items.AddRange(new object[] { "Computer Science", "Engineering", "Business", "Mathematics", "Physics", "Chemistry" });
            this.cmbDepartment.Location = new System.Drawing.Point(440, 228);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(200, 23);
            this.cmbDepartment.TabIndex = 13;

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(40, 270);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 38);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add Professor";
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

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(270, 270);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.btnAssignCourse.BackColor = System.Drawing.Color.FromArgb(237, 108, 2);
            this.btnAssignCourse.FlatStyle = FlatStyle.Flat;
            this.btnAssignCourse.ForeColor = System.Drawing.Color.White;
            this.btnAssignCourse.Location = new System.Drawing.Point(380, 270);
            this.btnAssignCourse.Name = "btnAssignCourse";
            this.btnAssignCourse.Size = new System.Drawing.Size(120, 38);
            this.btnAssignCourse.TabIndex = 17;
            this.btnAssignCourse.Text = "Assign Course";
            this.btnAssignCourse.UseVisualStyleBackColor = false;
            this.btnAssignCourse.Click += new System.EventHandler(this.BtnAssignCourse_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(510, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 38);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // Validation
            this.lblValidationMessage.ForeColor = System.Drawing.Color.Red;
            this.lblValidationMessage.Location = new System.Drawing.Point(40, 320);
            this.lblValidationMessage.Name = "lblValidationMessage";
            this.lblValidationMessage.Size = new System.Drawing.Size(600, 25);
            this.lblValidationMessage.TabIndex = 19;
            this.lblValidationMessage.Text = "";

            // Search
            this.txtSearch.Location = new System.Drawing.Point(140, 360);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.TabIndex = 20;
            this.txtSearch.Text = "Search by name or email...";

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(450, 358);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.TabIndex = 21;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            // DataGridView
            this.dgvProfessors.BackgroundColor = System.Drawing.Color.White;
            this.dgvProfessors.Location = new System.Drawing.Point(20, 405);
            this.dgvProfessors.Name = "dgvProfessors";
            this.dgvProfessors.RowHeadersVisible = false;
            this.dgvProfessors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProfessors.Size = new System.Drawing.Size(1160, 310);
            this.dgvProfessors.TabIndex = 22;
            this.dgvProfessors.CellClick += new DataGridViewCellEventHandler(this.DgvProfessors_CellClick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblValidationMessage);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAssignCourse);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.lblDept);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvProfessors);
            this.Controls.Add(this.statsPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ProfessorManagementForm";
            this.Text = "Professor Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfessors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}