namespace ULMS_Project.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel contentArea;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TextBox txtGlobalSearch;
        private System.Windows.Forms.Label lblUserProfile;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnProfessors;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnAssignments;
        private System.Windows.Forms.Button btnGrading;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTagline;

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
            this.sidebar = new System.Windows.Forms.Panel();
            this.contentArea = new System.Windows.Forms.Panel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.txtGlobalSearch = new System.Windows.Forms.TextBox();
            this.lblUserProfile = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnProfessors = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnAssignments = new System.Windows.Forms.Button();
            this.btnGrading = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();

            // sidebar
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.sidebar.Controls.Add(this.lblTagline);
            this.sidebar.Controls.Add(this.lblLogo);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.btnStudents);
            this.sidebar.Controls.Add(this.btnProfessors);
            this.sidebar.Controls.Add(this.btnCourses);
            this.sidebar.Controls.Add(this.btnDepartments);
            this.sidebar.Controls.Add(this.btnAssignments);
            this.sidebar.Controls.Add(this.btnGrading);
            this.sidebar.Controls.Add(this.btnReports);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(250, 800);
            this.sidebar.TabIndex = 0;

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(85, 37);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "ULMS";

            // lblTagline
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(160, 170, 180);
            this.lblTagline.Location = new System.Drawing.Point(22, 65);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(202, 15);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "University Learning System";

            // btnDashboard
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(250, 45);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.NavButton_Click);

            // btnStudents
            this.btnStudents.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnStudents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnStudents.ForeColor = System.Drawing.Color.White;
            this.btnStudents.Location = new System.Drawing.Point(0, 150);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnStudents.Size = new System.Drawing.Size(250, 45);
            this.btnStudents.TabIndex = 3;
            this.btnStudents.Text = "Students";
            this.btnStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.UseVisualStyleBackColor = false;
            this.btnStudents.Click += new System.EventHandler(this.NavButton_Click);

            // btnProfessors
            this.btnProfessors.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnProfessors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfessors.FlatAppearance.BorderSize = 0;
            this.btnProfessors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfessors.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnProfessors.ForeColor = System.Drawing.Color.White;
            this.btnProfessors.Location = new System.Drawing.Point(0, 200);
            this.btnProfessors.Name = "btnProfessors";
            this.btnProfessors.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnProfessors.Size = new System.Drawing.Size(250, 45);
            this.btnProfessors.TabIndex = 4;
            this.btnProfessors.Text = "Professors";
            this.btnProfessors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfessors.UseVisualStyleBackColor = false;
            this.btnProfessors.Click += new System.EventHandler(this.NavButton_Click);

            // btnCourses
            this.btnCourses.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnCourses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCourses.FlatAppearance.BorderSize = 0;
            this.btnCourses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCourses.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnCourses.ForeColor = System.Drawing.Color.White;
            this.btnCourses.Location = new System.Drawing.Point(0, 250);
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnCourses.Size = new System.Drawing.Size(250, 45);
            this.btnCourses.TabIndex = 5;
            this.btnCourses.Text = "Courses";
            this.btnCourses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCourses.UseVisualStyleBackColor = false;
            this.btnCourses.Click += new System.EventHandler(this.NavButton_Click);

            // btnDepartments
            this.btnDepartments.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnDepartments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDepartments.FlatAppearance.BorderSize = 0;
            this.btnDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepartments.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnDepartments.ForeColor = System.Drawing.Color.White;
            this.btnDepartments.Location = new System.Drawing.Point(0, 300);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnDepartments.Size = new System.Drawing.Size(250, 45);
            this.btnDepartments.TabIndex = 6;
            this.btnDepartments.Text = "Departments";
            this.btnDepartments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDepartments.UseVisualStyleBackColor = false;
            this.btnDepartments.Click += new System.EventHandler(this.NavButton_Click);

            // btnAssignments
            this.btnAssignments.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnAssignments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignments.FlatAppearance.BorderSize = 0;
            this.btnAssignments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignments.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnAssignments.ForeColor = System.Drawing.Color.White;
            this.btnAssignments.Location = new System.Drawing.Point(0, 350);
            this.btnAssignments.Name = "btnAssignments";
            this.btnAssignments.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnAssignments.Size = new System.Drawing.Size(250, 45);
            this.btnAssignments.TabIndex = 7;
            this.btnAssignments.Text = "Assignments";
            this.btnAssignments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssignments.UseVisualStyleBackColor = false;
            this.btnAssignments.Click += new System.EventHandler(this.NavButton_Click);

            // btnGrading
            this.btnGrading.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnGrading.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrading.FlatAppearance.BorderSize = 0;
            this.btnGrading.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrading.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnGrading.ForeColor = System.Drawing.Color.White;
            this.btnGrading.Location = new System.Drawing.Point(0, 400);
            this.btnGrading.Name = "btnGrading";
            this.btnGrading.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnGrading.Size = new System.Drawing.Size(250, 45);
            this.btnGrading.TabIndex = 8;
            this.btnGrading.Text = "Grading";
            this.btnGrading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGrading.UseVisualStyleBackColor = false;
            this.btnGrading.Click += new System.EventHandler(this.NavButton_Click);

            // btnReports
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(28, 35, 45);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 450);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(250, 45);
            this.btnReports.TabIndex = 9;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.NavButton_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 750);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(250, 45);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblPageTitle);
            this.headerPanel.Controls.Add(this.txtGlobalSearch);
            this.headerPanel.Controls.Add(this.lblUserProfile);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(250, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(850, 70);
            this.headerPanel.TabIndex = 1;

            // lblPageTitle
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 40, 50);
            this.lblPageTitle.Location = new System.Drawing.Point(20, 18);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(132, 32);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";

            // txtGlobalSearch
            this.txtGlobalSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGlobalSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGlobalSearch.Location = new System.Drawing.Point(500, 20);
            this.txtGlobalSearch.Name = "txtGlobalSearch";
            this.txtGlobalSearch.Size = new System.Drawing.Size(250, 25);
            this.txtGlobalSearch.TabIndex = 1;
            this.txtGlobalSearch.Text = "Search...";

            // lblUserProfile
            this.lblUserProfile.AutoSize = true;
            this.lblUserProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUserProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserProfile.ForeColor = System.Drawing.Color.FromArgb(70, 80, 90);
            this.lblUserProfile.Location = new System.Drawing.Point(770, 23);
            this.lblUserProfile.Name = "lblUserProfile";
            this.lblUserProfile.Size = new System.Drawing.Size(52, 19);
            this.lblUserProfile.TabIndex = 2;
            this.lblUserProfile.Text = "Admin";

            // contentArea
            this.contentArea.AutoScroll = true;
            this.contentArea.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.contentArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentArea.Location = new System.Drawing.Point(250, 70);
            this.contentArea.Name = "contentArea";
            this.contentArea.Size = new System.Drawing.Size(850, 730);
            this.contentArea.TabIndex = 2;

            // MainDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 800);
            this.Controls.Add(this.contentArea);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ULMS";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}