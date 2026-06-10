using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class DepartmentManagementForm : Form
    {
        private int selectedDeptId = -1;

        public DepartmentManagementForm()
        {
            InitializeComponent();
            this.Text = "Department Management";
            LoadDepartments();
            LoadHeadProfessors();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                MessageBox.Show("Department " + txtDeptName.Text + " added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDepartments();
                UpdateStatistics();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDeptId == -1)
            {
                lblValidationMessage.Text = "Please select a department to update.";
                return;
            }
            if (ValidateFields())
            {
                MessageBox.Show("Department ID " + selectedDeptId + " updated.",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDepartments();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDeptId == -1)
            {
                lblValidationMessage.Text = "Please select a department to disable.";
                return;
            }
            DialogResult result = MessageBox.Show("Disable department " + txtDeptName.Text + "?",
                "Confirm Disable", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Department disabled.", "Disabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDepartments();
                UpdateStatistics();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchDepartments();
        }

        private void DgvDepartments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedDeptId = Convert.ToInt32(dgvDepartments.Rows[e.RowIndex].Cells["DeptID"].Value);
                txtDeptCode.Text = dgvDepartments.Rows[e.RowIndex].Cells["Code"].Value.ToString();
                txtDeptName.Text = dgvDepartments.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                cmbHeadProfessor.SelectedItem = dgvDepartments.Rows[e.RowIndex].Cells["HeadProfessor"].Value.ToString();
                lblValidationMessage.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtDeptCode.Text))
            {
                lblValidationMessage.Text = "Department Code is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDeptName.Text))
            {
                lblValidationMessage.Text = "Department Name is required.";
                return false;
            }
            lblValidationMessage.Text = "";
            return true;
        }

        private void ClearFields()
        {
            txtDeptCode.Text = txtDeptName.Text = "";
            cmbHeadProfessor.SelectedIndex = 0;
            selectedDeptId = -1;
            lblValidationMessage.Text = "";
        }

        private void SearchDepartments()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadDepartments(searchTerm);
        }

        private void UpdateStatistics()
        {
            int total = dgvDepartments.Rows.Count;
            lblTotalDepartments.Text = "Total Departments: " + total;
        }

        private void LoadHeadProfessors()
        {
            cmbHeadProfessor.Items.AddRange(new[] { "Dr. Alan Turing", "Dr. Marie Curie", "Dr. Ada Lovelace", "Dr. Nikola Tesla", "None" });
            cmbHeadProfessor.SelectedIndex = 0;
        }

        private void LoadDepartments(string filter = "")
        {
            var departments = new[]
            {
                new { DeptID = 1, Code = "CS", Name = "Computer Science", HeadProfessor = "Dr. Alan Turing", TotalCourses = 12, TotalStudents = 450 },
                new { DeptID = 2, Code = "PHY", Name = "Physics", HeadProfessor = "Dr. Marie Curie", TotalCourses = 8, TotalStudents = 210 },
                new { DeptID = 3, Code = "MTH", Name = "Mathematics", HeadProfessor = "Dr. Ada Lovelace", TotalCourses = 10, TotalStudents = 320 },
                new { DeptID = 4, Code = "ENG", Name = "Engineering", HeadProfessor = "Dr. Nikola Tesla", TotalCourses = 15, TotalStudents = 580 },
                new { DeptID = 5, Code = "BUS", Name = "Business", HeadProfessor = "None", TotalCourses = 9, TotalStudents = 290 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = departments.Where(d => d.Code.ToLower().Contains(filter) || d.Name.ToLower().Contains(filter)).ToArray();
                dgvDepartments.DataSource = filtered;
            }
            else
            {
                dgvDepartments.DataSource = departments;
            }
            UpdateStatistics();
        }
    }
}