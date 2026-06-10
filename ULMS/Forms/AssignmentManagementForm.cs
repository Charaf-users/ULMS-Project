using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class AssignmentManagementForm : Form
    {
        private int selectedAssignmentId = -1;

        public AssignmentManagementForm()
        {
            InitializeComponent();
            this.Text = "Assignment Management";
            LoadCourses();
            LoadAssignments();
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                MessageBox.Show("Assignment '" + txtTitle.Text + "' created successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAssignments();
                UpdateStatistics();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAssignmentId == -1)
            {
                lblValidationMessage.Text = "Please select an assignment to update.";
                return;
            }
            if (ValidateFields())
            {
                MessageBox.Show("Assignment ID " + selectedAssignmentId + " updated.",
                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAssignments();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAssignmentId == -1)
            {
                lblValidationMessage.Text = "Please select an assignment to delete.";
                return;
            }
            DialogResult result = MessageBox.Show("Delete assignment '" + txtTitle.Text + "'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Assignment deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAssignments();
                UpdateStatistics();
            }
        }

        private void BtnPublish_Click(object sender, EventArgs e)
        {
            if (selectedAssignmentId == -1)
            {
                lblValidationMessage.Text = "Please select an assignment to publish.";
                return;
            }
            MessageBox.Show("Assignment '" + txtTitle.Text + "' published to students.",
                "Published", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchAssignments();
        }

        private void DgvAssignments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedAssignmentId = Convert.ToInt32(dgvAssignments.Rows[e.RowIndex].Cells["AssignID"].Value);
                cmbCourse.SelectedItem = dgvAssignments.Rows[e.RowIndex].Cells["Course"].Value.ToString();
                txtTitle.Text = dgvAssignments.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                txtDescription.Text = dgvAssignments.Rows[e.RowIndex].Cells["Description"].Value.ToString();
                txtMaxMarks.Text = dgvAssignments.Rows[e.RowIndex].Cells["MaxMarks"].Value.ToString();
                dtpDueDate.Value = Convert.ToDateTime(dgvAssignments.Rows[e.RowIndex].Cells["DueDate"].Value);
                chkPublished.Checked = dgvAssignments.Rows[e.RowIndex].Cells["Published"].Value.ToString() == "Yes";
                lblValidationMessage.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (cmbCourse.SelectedItem == null)
            {
                lblValidationMessage.Text = "Please select a course.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblValidationMessage.Text = "Assignment title is required.";
                return false;
            }
            int marks;
            if (!int.TryParse(txtMaxMarks.Text, out marks) || marks <= 0)
            {
                lblValidationMessage.Text = "Please enter valid max marks.";
                return false;
            }
            if (dtpDueDate.Value <= DateTime.Now)
            {
                lblValidationMessage.Text = "Due date must be in the future.";
                return false;
            }
            lblValidationMessage.Text = "";
            return true;
        }

        private void ClearFields()
        {
            cmbCourse.SelectedIndex = 0;
            txtTitle.Text = txtDescription.Text = txtMaxMarks.Text = "";
            dtpDueDate.Value = DateTime.Now.AddDays(7);
            chkPublished.Checked = false;
            selectedAssignmentId = -1;
            lblValidationMessage.Text = "";
        }

        private void SearchAssignments()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadAssignments(searchTerm);
        }

        private void UpdateStatistics()
        {
            int total = dgvAssignments.Rows.Count;
            lblTotalAssignments.Text = "Total Assignments: " + total;
        }

        private void LoadCourses()
        {
            cmbCourse.Items.AddRange(new[] { "CS101 - Programming", "PHY201 - Physics", "MTH101 - Calculus", "ENG101 - Mechanics" });
            cmbCourse.SelectedIndex = 0;
        }

        private void LoadAssignments(string filter = "")
        {
            var assignments = new[]
            {
                new { AssignID = 1, Course = "CS101 - Programming", Title = "Programming Assignment 1", Description = "Basic algorithms", MaxMarks = 100, DueDate = "2025-04-15", Published = "Yes", Submissions = 42 },
                new { AssignID = 2, Course = "PHY201 - Physics", Title = "Lab Report 1", Description = "Physics experiment", MaxMarks = 50, DueDate = "2025-04-20", Published = "No", Submissions = 0 },
                new { AssignID = 3, Course = "MTH101 - Calculus", Title = "Problem Set 3", Description = "Derivatives", MaxMarks = 100, DueDate = "2025-04-18", Published = "Yes", Submissions = 38 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = assignments.Where(a => a.Title.ToLower().Contains(filter) || a.Course.ToLower().Contains(filter)).ToArray();
                dgvAssignments.DataSource = filtered;
            }
            else
            {
                dgvAssignments.DataSource = assignments;
            }
            UpdateStatistics();
        }
    }
}