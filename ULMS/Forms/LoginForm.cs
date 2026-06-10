using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblErrorMessage.Text = "Please enter both username and password.";
                return;
            }

            if (username == "admin" && password == "admin123")
            {
                MainDashboardForm dashboard = new MainDashboardForm("Administrator");
                dashboard.Show();
                this.Hide();
            }
            else if (username == "professor" && password == "prof123")
            {
                MainDashboardForm dashboard = new MainDashboardForm("Professor");
                dashboard.Show();
                this.Hide();
            }
            else if (username == "student" && password == "student123")
            {
                MainDashboardForm dashboard = new MainDashboardForm("Student");
                dashboard.Show();
                this.Hide();
            }
            else
            {
                lblErrorMessage.Text = "Invalid username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void LblForgotPassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Contact administrator at support@ulms.edu", "Password Reset",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GradientBg_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(gradientBg.ClientRectangle,
                Color.FromArgb(25, 55, 85), Color.FromArgb(15, 35, 55), 90f))
            {
                e.Graphics.FillRectangle(brush, gradientBg.ClientRectangle);
            }
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath path = GetRoundedRectangle(cardPanel.ClientRectangle, 24);
            cardPanel.Region = new Region(path);
            using (Pen pen = new Pen(Color.FromArgb(220, 220, 240), 1))
                e.Graphics.DrawPath(pen, path);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}