using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    public partial class GradingForm : Form
    {
        public GradingForm()
        {
            InitializeComponent();
            this.Text = "Grading Management";
            LoadSubmissions();
            LoadComboBoxes();
        }

        private void BtnSaveGrade_Click(object sender, EventArgs e)
        {
            if (ValidateGrade())
            {
                MessageBox.Show("Grade saved for " + cmbStudent.SelectedItem.ToString(),
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSubmissions();
            }
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            SearchSubmissions();
        }

        private void CalculateFinalGrade()
        {
            double awarded, penalty, max;
            if (double.TryParse(txtMarksAwarded.Text, out awarded) &&
                double.TryParse(txtPenalty.Text, out penalty) &&
                double.TryParse(txtMaxMarks.Text, out max))
            {
                double final = awarded - penalty;
                if (final < 0) final = 0;
                txtFinalGrade.Text = final.ToString("F2");

                if (final >= max * 0.9)
                    txtFinalGrade.BackColor = Color.LightGreen;
                else if (final >= max * 0.6)
                    txtFinalGrade.BackColor = Color.LightYellow;
                else
                    txtFinalGrade.BackColor = Color.LightPink;
            }
            else
            {
                txtFinalGrade.Text = "";
            }
        }

        private void TxtMarksAwarded_TextChanged(object sender, EventArgs e)
        {
            CalculateFinalGrade();
        }

        private void TxtPenalty_TextChanged(object sender, EventArgs e)
        {
            CalculateFinalGrade();
        }

        private void DgvSubmissions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtPreview.Text = "Submission Details:\n\n" +
                    "Student: " + dgvSubmissions.Rows[e.RowIndex].Cells["Student"].Value.ToString() + "\n" +
                    "Assignment: " + dgvSubmissions.Rows[e.RowIndex].Cells["Assignment"].Value.ToString() + "\n" +
                    "Submitted: " + dgvSubmissions.Rows[e.RowIndex].Cells["SubmittedOn"].Value.ToString() + "\n" +
                    "Status: " + dgvSubmissions.Rows[e.RowIndex].Cells["Status"].Value.ToString() + "\n\n" +
                    "Submission Content:\nLorem ipsum dolor sit amet, consectetur adipiscing elit.";

                cmbStudent.SelectedItem = dgvSubmissions.Rows[e.RowIndex].Cells["Student"].Value.ToString();
                cmbAssignment.SelectedItem = dgvSubmissions.Rows[e.RowIndex].Cells["Assignment"].Value.ToString();
                txtMaxMarks.Text = "100";
                txtMarksAwarded.Text = dgvSubmissions.Rows[e.RowIndex].Cells["Marks"].Value.ToString();
                txtPenalty.Text = "0";
            }
        }

        private bool ValidateGrade()
        {
            if (cmbStudent.SelectedItem == null || cmbAssignment.SelectedItem == null)
            {
                MessageBox.Show("Please select a student and assignment.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            double awarded;
            if (!double.TryParse(txtMarksAwarded.Text, out awarded))
            {
                MessageBox.Show("Please enter valid marks.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void SearchSubmissions()
        {
            string searchTerm = txtSearch.Text.ToLower();
            LoadSubmissions(searchTerm);
        }

        private void LoadComboBoxes()
        {
            cmbStudent.Items.AddRange(new[] { "John Smith", "Emily Davis", "Michael Lee", "Sarah Wilson" });
            cmbStudent.SelectedIndex = 0;
            cmbAssignment.Items.AddRange(new[] { "Math Exam", "Physics Lab", "Business Case Study", "Algorithms" });
            cmbAssignment.SelectedIndex = 0;
        }

        private void LoadSubmissions(string filter = "")
        {
            var submissions = new[]
            {
                new { Student = "John Smith", Assignment = "Math Exam", SubmittedOn = "2025-03-20", Status = "Graded", Marks = 85 },
                new { Student = "Emily Davis", Assignment = "Physics Lab", SubmittedOn = "2025-03-22", Status = "Pending", Marks = 0 },
                new { Student = "Michael Lee", Assignment = "Business Case Study", SubmittedOn = "2025-03-21", Status = "Graded", Marks = 78 },
                new { Student = "Sarah Wilson", Assignment = "Algorithms", SubmittedOn = "2025-03-23", Status = "Pending", Marks = 0 }
            };

            if (!string.IsNullOrEmpty(filter))
            {
                var filtered = submissions.Where(s => s.Student.ToLower().Contains(filter) || s.Assignment.ToLower().Contains(filter)).ToArray();
                dgvSubmissions.DataSource = filtered;
            }
            else
            {
                dgvSubmissions.DataSource = submissions;
            }
        }
    }
}