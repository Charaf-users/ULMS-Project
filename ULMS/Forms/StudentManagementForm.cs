using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class StudentManagementForm : Form
    {
        private int selectedStudentId = -1;

        public StudentManagementForm()
        {
            InitializeComponent();
            this.Text = "Student Management";
            LoadStudents();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                MessageBox.Show("Student " + txtFirstName.Text + " " + txtLastName.Text + " added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                lblValidationMessage.Text = "Please select a student to update.";
                return;
            }
            if (ValidateFields())
            {
                MessageBox.Show("Student ID " + selectedStudentId + " updated.",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                lblValidationMessage.Text = "Please select a student to delete.";
                return;
            }
            DialogResult result = MessageBox.Show("Delete student ID " + selectedStudentId + "?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Student deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                lblValidationMessage.Text = "Please select a student.";
                return;
            }
            MessageBox.Show("Password reset email sent.", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchStudents();
        }

        private void DgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedStudentId = Convert.ToInt32(dgvStudents.Rows[e.RowIndex].Cells["StudentID"].Value);
                string fullName = dgvStudents.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                string[] names = fullName.Split(' ');
                txtFirstName.Text = names.Length > 0 ? names[0] : "";
                txtLastName.Text = names.Length > 1 ? names[1] : "";
                txtEmail.Text = dgvStudents.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                cmbDepartment.SelectedItem = dgvStudents.Rows[e.RowIndex].Cells["Department"].Value.ToString();
                cmbStatus.SelectedItem = dgvStudents.Rows[e.RowIndex].Cells["Status"].Value.ToString();
                lblValidationMessage.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblValidationMessage.Text = "First and Last Name required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                lblValidationMessage.Text = "Valid email required.";
                return false;
            }
            lblValidationMessage.Text = "";
            return true;
        }

        private void ClearFields()
        {
            txtFirstName.Text = txtLastName.Text = txtEmail.Text = txtNIN.Text = txtUsername.Text = txtPassword.Text = "";
            cmbDepartment.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            selectedStudentId = -1;
            lblValidationMessage.Text = "";
        }

        private void SearchStudents()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadStudents(searchTerm);
        }

        private void LoadStudents(string filter = "")
        {
            var students = new[]
            {
                new { StudentID = 1001, FullName = "John Smith", Email = "john@ulms.edu", Department = "Computer Science", Status = "Active", GPA = 3.8 },
                new { StudentID = 1002, FullName = "Emily Davis", Email = "emily@ulms.edu", Department = "Engineering", Status = "Active", GPA = 3.5 },
                new { StudentID = 1003, FullName = "Michael Lee", Email = "michael@ulms.edu", Department = "Business", Status = "Inactive", GPA = 2.9 },
                new { StudentID = 1004, FullName = "Sarah Wilson", Email = "sarah@ulms.edu", Department = "Computer Science", Status = "Active", GPA = 3.9 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = students.Where(s => s.FullName.ToLower().Contains(filter) || s.Email.ToLower().Contains(filter)).ToArray();
                dgvStudents.DataSource = filtered;
            }
            else
            {
                dgvStudents.DataSource = students;
            }
        }
    }
}