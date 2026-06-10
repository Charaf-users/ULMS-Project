using System;
using System.Drawing;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class MainDashboardForm : Form
    {
        private string userRole;

        public MainDashboardForm(string role)
        {
            userRole = role;
            InitializeComponent();
            this.Text = "ULMS - Dashboard";
            this.WindowState = FormWindowState.Maximized;
            lblUserProfile.Text = "👤 " + role;
            LoadDashboard();
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn == btnLogout) return;

            foreach (Control ctrl in sidebar.Controls)
            {
                if (ctrl is Button b && b != btnLogout)
                {
                    b.BackColor = Color.FromArgb(28, 35, 45);
                    b.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
                }
            }
            btn.BackColor = Color.FromArgb(52, 102, 152);
            btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

            string text = btn.Text;
            if (text.Contains("Dashboard")) LoadDashboard();
            else if (text.Contains("Students")) OpenChildForm(new StudentManagementForm());
            else if (text.Contains("Professors")) OpenChildForm(new ProfessorManagementForm());
            else if (text.Contains("Courses")) OpenChildForm(new CourseManagementForm());
            else if (text.Contains("Departments")) OpenChildForm(new DepartmentManagementForm());
            else if (text.Contains("Assignments")) OpenChildForm(new AssignmentManagementForm());
            else if (text.Contains("Grading")) OpenChildForm(new GradingForm());
            else if (text.Contains("Reports")) OpenChildForm(new ReportsForm());
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            contentArea.Controls.Clear();
            contentArea.Controls.Add(childForm);
            childForm.Show();
            lblPageTitle.Text = childForm.Text;
        }

        private void LoadDashboard()
        {
            contentArea.Controls.Clear();
            contentArea.BackColor = Color.FromArgb(248, 250, 252);

            Label welcome = new Label
            {
                Text = "Welcome back, " + userRole + "!",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 50, 60)
            };
            contentArea.Controls.Add(welcome);

            Label dateLabel = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(35, 75),
                AutoSize = true
            };
            contentArea.Controls.Add(dateLabel);

            string[] titles = { "Total Students", "Active Courses", "Professors", "Departments", "Pending", "Avg GPA" };
            string[] values = { "1,284", "48", "42", "8", "156", "3.42" };
            int[] colors = { 52, 46, 237, 123, 211, 0 };
            int cardWidth = (contentArea.Width - 80) / 3;

            for (int i = 0; i < 6; i++)
            {
                int row = i / 3;
                int col = i % 3;
                Panel card = new Panel
                {
                    Size = new Size(cardWidth, 110),
                    Location = new Point(25 + col * (cardWidth + 15), 130 + row * 130),
                    BackColor = Color.White
                };
                Label titleLabel = new Label
                {
                    Text = titles[i],
                    Font = new Font("Segoe UI", 11, FontStyle.Regular),
                    ForeColor = Color.Gray,
                    Location = new Point(20, 20),
                    AutoSize = true
                };
                Label valueLabel = new Label
                {
                    Text = values[i],
                    Font = new Font("Segoe UI", 28, FontStyle.Bold),
                    ForeColor = Color.FromArgb(colors[i], 102, 152),
                    Location = new Point(20, 55),
                    AutoSize = true
                };
                card.Controls.Add(titleLabel);
                card.Controls.Add(valueLabel);
                contentArea.Controls.Add(card);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginForm().Show();
        }
    }
}