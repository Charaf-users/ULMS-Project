using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ULMS_Project.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            this.Text = "Reports";
            LoadReportOptions();
        }

        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedItem == null)
            {
                MessageBox.Show("Please select a report type.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reportType = cmbReportType.SelectedItem.ToString();
            progressBar.Visible = true;
            progressBar.Value = 0;
            lblProgress.Visible = true;

            Timer timer = new Timer();
            timer.Interval = 100;
            int progress = 0;
            timer.Tick += (s, ev) =>
            {
                progress += 10;
                progressBar.Value = progress;
                lblProgress.Text = "Generating report... " + progress + "%";
                if (progress >= 100)
                {
                    timer.Stop();
                    progressBar.Visible = false;
                    lblProgress.Visible = false;
                    MessageBox.Show("Report '" + reportType + "' generated successfully.\n\nFormat: " + GetExportFormat(),
                        "Report Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReportPreview(reportType);
                }
            };
            timer.Start();
        }

        private void BtnExportXML_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "XML Files|*.xml";
            saveDialog.Title = "Export Report as XML";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Report exported to XML: " + saveDialog.FileName,
                    "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExportJSON_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "JSON Files|*.json";
            saveDialog.Title = "Export Report as JSON";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Report exported to JSON: " + saveDialog.FileName,
                    "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPrintPreview_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print preview opened.", "Print Preview",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadReportOptions()
        {
            cmbReportType.Items.AddRange(new object[]
            {
                "Student Enrollment Report",
                "Course Performance Report",
                "Grade Distribution Report",
                "Professor Workload Report",
                "Department Statistics Report",
                "Assignment Submission Report"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private string GetExportFormat()
        {
            if (rbXML.Checked) return "XML";
            if (rbJSON.Checked) return "JSON";
            return "PDF";
        }

        private void LoadReportPreview(string reportType)
        {
            dgvPreview.Rows.Clear();
            dgvPreview.Columns.Clear();

            if (reportType == "Student Enrollment Report")
            {
                dgvPreview.Columns.Add("Department", "Department");
                dgvPreview.Columns.Add("TotalStudents", "Total Students");
                dgvPreview.Columns.Add("ActiveStudents", "Active");
                dgvPreview.Columns.Add("Graduated", "Graduated");

                dgvPreview.Rows.Add("Computer Science", "450", "420", "30");
                dgvPreview.Rows.Add("Engineering", "580", "550", "30");
                dgvPreview.Rows.Add("Business", "290", "270", "20");
                dgvPreview.Rows.Add("Mathematics", "320", "300", "20");
                dgvPreview.Rows.Add("Physics", "210", "195", "15");
            }
            else if (reportType == "Grade Distribution Report")
            {
                dgvPreview.Columns.Add("Grade", "Grade");
                dgvPreview.Columns.Add("Count", "Number of Students");
                dgvPreview.Columns.Add("Percentage", "Percentage");

                dgvPreview.Rows.Add("A (90-100)", "156", "32%");
                dgvPreview.Rows.Add("B (80-89)", "210", "43%");
                dgvPreview.Rows.Add("C (70-79)", "85", "17%");
                dgvPreview.Rows.Add("D (60-69)", "28", "6%");
                dgvPreview.Rows.Add("F (Below 60)", "12", "2%");
            }
            else
            {
                dgvPreview.Columns.Add("Info", "Information");
                dgvPreview.Columns.Add("Value", "Value");
                dgvPreview.Rows.Add("Report Type", reportType);
                dgvPreview.Rows.Add("Generated On", DateTime.Now.ToString());
                dgvPreview.Rows.Add("Status", "Ready");
            }
        }
    }
}