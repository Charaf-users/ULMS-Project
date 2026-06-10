using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class ProfessorManagementForm : Form
    {
        private int selectedProfessorId = -1;

        public ProfessorManagementForm()
        {
            InitializeComponent();
            this.Text = "Professor Management";
            LoadProfessors();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                MessageBox.Show("Professor " + txtFirstName.Text + " " + txtLastName.Text + " added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProfessors();
                UpdateStatistics();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProfessorId == -1)
            {
                lblValidationMessage.Text = "Please select a professor to update.";
                return;
            }
            if (ValidateFields())
            {
                MessageBox.Show("Professor ID " + selectedProfessorId + " updated.",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProfessors();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProfessorId == -1)
            {
                lblValidationMessage.Text = "Please select a professor to delete.";
                return;
            }
            DialogResult result = MessageBox.Show("Delete professor " + txtFirstName.Text + " " + txtLastName.Text + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Professor deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProfessors();
                UpdateStatistics();
            }
        }

        private void BtnAssignCourse_Click(object sender, EventArgs e)
        {
            if (selectedProfessorId == -1)
            {
                lblValidationMessage.Text = "Please select a professor to assign course.";
                return;
            }
            MessageBox.Show("Course assignment dialog for Professor ID " + selectedProfessorId,
                "Assign Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchProfessors();
        }

        private void DgvProfessors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProfessorId = Convert.ToInt32(dgvProfessors.Rows[e.RowIndex].Cells["ProfessorID"].Value);
                string fullName = dgvProfessors.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                string[] names = fullName.Split(' ');
                txtFirstName.Text = names.Length > 0 ? names[0] : "";
                txtLastName.Text = names.Length > 1 ? names[1] : "";
                txtEmail.Text = dgvProfessors.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                cmbDepartment.SelectedItem = dgvProfessors.Rows[e.RowIndex].Cells["Department"].Value.ToString();
                lblValidationMessage.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblValidationMessage.Text = "First Name and Last Name are required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                lblValidationMessage.Text = "Please enter a valid email address.";
                return false;
            }
            lblValidationMessage.Text = "";
            return true;
        }

        private void ClearFields()
        {
            txtFirstName.Text = txtLastName.Text = txtEmail.Text = txtUsername.Text = txtPassword.Text = "";
            cmbDepartment.SelectedIndex = 0;
            selectedProfessorId = -1;
            lblValidationMessage.Text = "";
        }

        private void SearchProfessors()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadProfessors(searchTerm);
        }

        private void UpdateStatistics()
        {
            int total = dgvProfessors.Rows.Count;
            lblTotalProfessors.Text = "Total Professors: " + total;
        }

        private void LoadProfessors(string filter = "")
        {
            var professors = new[]
            {
                new { ProfessorID = 201, FullName = "Dr. Alan Turing", Email = "alan.turing@ulms.edu", Department = "Computer Science", CoursesAssigned = 3 },
                new { ProfessorID = 202, FullName = "Dr. Marie Curie", Email = "marie.curie@ulms.edu", Department = "Physics", CoursesAssigned = 2 },
                new { ProfessorID = 203, FullName = "Dr. Ada Lovelace", Email = "ada.lovelace@ulms.edu", Department = "Mathematics", CoursesAssigned = 2 },
                new { ProfessorID = 204, FullName = "Dr. Nikola Tesla", Email = "nikola.tesla@ulms.edu", Department = "Engineering", CoursesAssigned = 4 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = professors.Where(p => p.FullName.ToLower().Contains(filter) || p.Email.ToLower().Contains(filter)).ToArray();
                dgvProfessors.DataSource = filtered;
            }
            else
            {
                dgvProfessors.DataSource = professors;
            }
            UpdateStatistics();
        }
    }
}