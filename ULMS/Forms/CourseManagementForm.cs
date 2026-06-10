using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class CourseManagementForm : Form
    {
        private int selectedCourseId = -1;

        public CourseManagementForm()
        {
            InitializeComponent();
            this.Text = "Course Management";
            LoadCourses();
            LoadComboBoxes();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                MessageBox.Show("Course " + txtCourseName.Text + " added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCourses();
                UpdateStatistics();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == -1)
            {
                lblValidationMessage.Text = "Please select a course to update.";
                return;
            }
            if (ValidateFields())
            {
                MessageBox.Show("Course ID " + selectedCourseId + " updated.",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCourses();
            }
        }

        private void BtnArchive_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == -1)
            {
                lblValidationMessage.Text = "Please select a course to archive.";
                return;
            }
            DialogResult result = MessageBox.Show("Archive course " + txtCourseCode.Text + "?",
                "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Course archived.", "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCourses();
                UpdateStatistics();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchCourses();
        }

        private void DgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCourseId = Convert.ToInt32(dgvCourses.Rows[e.RowIndex].Cells["CourseID"].Value);
                txtCourseCode.Text = dgvCourses.Rows[e.RowIndex].Cells["Code"].Value.ToString();
                txtCourseName.Text = dgvCourses.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtCredits.Text = dgvCourses.Rows[e.RowIndex].Cells["Credits"].Value.ToString();
                txtCapacity.Text = dgvCourses.Rows[e.RowIndex].Cells["Capacity"].Value.ToString();
                cmbDepartment.SelectedItem = dgvCourses.Rows[e.RowIndex].Cells["Department"].Value.ToString();
                cmbProfessor.SelectedItem = dgvCourses.Rows[e.RowIndex].Cells["Professor"].Value.ToString();
                lblValidationMessage.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text))
            {
                lblValidationMessage.Text = "Course Code is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                lblValidationMessage.Text = "Course Name is required.";
                return false;
            }
            int credits;
            if (!int.TryParse(txtCredits.Text, out credits) || credits < 1 || credits > 6)
            {
                lblValidationMessage.Text = "Credits must be between 1 and 6.";
                return false;
            }
            int capacity;
            if (!int.TryParse(txtCapacity.Text, out capacity) || capacity < 5 || capacity > 200)
            {
                lblValidationMessage.Text = "Capacity must be between 5 and 200.";
                return false;
            }
            lblValidationMessage.Text = "";
            return true;
        }

        private void ClearFields()
        {
            txtCourseCode.Text = txtCourseName.Text = txtCredits.Text = txtCapacity.Text = "";
            cmbDepartment.SelectedIndex = 0;
            cmbProfessor.SelectedIndex = 0;
            selectedCourseId = -1;
            lblValidationMessage.Text = "";
        }

        private void SearchCourses()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadCourses(searchTerm);
        }

        private void UpdateStatistics()
        {
            int total = dgvCourses.Rows.Count;
            lblTotalCourses.Text = "Total Courses: " + total;
        }

        private void LoadComboBoxes()
        {
            cmbDepartment.Items.AddRange(new[] { "Computer Science", "Engineering", "Business", "Mathematics", "Physics", "Chemistry" });
            cmbDepartment.SelectedIndex = 0;
            cmbProfessor.Items.AddRange(new[] { "Dr. Alan Turing", "Dr. Marie Curie", "Dr. Ada Lovelace", "Dr. Nikola Tesla" });
            cmbProfessor.SelectedIndex = 0;
        }

        private void LoadCourses(string filter = "")
        {
            var courses = new[]
            {
                new { CourseID = 301, Code = "CS101", Name = "Intro to Programming", Credits = 3, Capacity = 50, Department = "Computer Science", Professor = "Dr. Alan Turing", Enrolled = 42 },
                new { CourseID = 302, Code = "PHY201", Name = "Physics I", Credits = 4, Capacity = 40, Department = "Physics", Professor = "Dr. Marie Curie", Enrolled = 38 },
                new { CourseID = 303, Code = "MTH101", Name = "Calculus I", Credits = 3, Capacity = 60, Department = "Mathematics", Professor = "Dr. Ada Lovelace", Enrolled = 55 },
                new { CourseID = 304, Code = "ENG101", Name = "Engineering Mechanics", Credits = 3, Capacity = 45, Department = "Engineering", Professor = "Dr. Nikola Tesla", Enrolled = 40 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = courses.Where(c => c.Code.ToLower().Contains(filter) || c.Name.ToLower().Contains(filter)).ToArray();
                dgvCourses.DataSource = filtered;
            }
            else
            {
                dgvCourses.DataSource = courses;
            }
            UpdateStatistics();
        }
    }
}