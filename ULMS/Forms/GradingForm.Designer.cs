using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class GradingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvSubmissions;
        private System.Windows.Forms.ComboBox cmbStudent, cmbAssignment;
        private System.Windows.Forms.TextBox txtMaxMarks, txtMarksAwarded, txtPenalty, txtFinalGrade, txtSearch, txtPreview;
        private System.Windows.Forms.Button btnSaveGrade, btnFilter;
        private System.Windows.Forms.Panel filterPanel, gradingPanel, previewPanel;
        private System.Windows.Forms.Label lblStudent, lblAssignment, lblMaxMarks, lblMarksAwarded, lblPenalty, lblFinalGrade;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.filterPanel = new System.Windows.Forms.Panel();
            this.gradingPanel = new System.Windows.Forms.Panel();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.dgvSubmissions = new System.Windows.Forms.DataGridView();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.cmbAssignment = new System.Windows.Forms.ComboBox();
            this.txtMaxMarks = new System.Windows.Forms.TextBox();
            this.txtMarksAwarded = new System.Windows.Forms.TextBox();
            this.txtPenalty = new System.Windows.Forms.TextBox();
            this.txtFinalGrade = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtPreview = new System.Windows.Forms.TextBox();
            this.btnSaveGrade = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.lblStudent = new System.Windows.Forms.Label();
            this.lblAssignment = new System.Windows.Forms.Label();
            this.lblMaxMarks = new System.Windows.Forms.Label();
            this.lblMarksAwarded = new System.Windows.Forms.Label();
            this.lblPenalty = new System.Windows.Forms.Label();
            this.lblFinalGrade = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubmissions)).BeginInit();
            this.SuspendLayout();

            // filterPanel
            this.filterPanel.BackColor = System.Drawing.Color.White;
            this.filterPanel.Location = new System.Drawing.Point(20, 20);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(1160, 60);
            this.filterPanel.TabIndex = 0;

            // gradingPanel
            this.gradingPanel.BackColor = System.Drawing.Color.White;
            this.gradingPanel.Location = new System.Drawing.Point(20, 95);
            this.gradingPanel.Name = "gradingPanel";
            this.gradingPanel.Size = new System.Drawing.Size(580, 280);
            this.gradingPanel.TabIndex = 1;

            // previewPanel
            this.previewPanel.BackColor = System.Drawing.Color.White;
            this.previewPanel.Location = new System.Drawing.Point(620, 95);
            this.previewPanel.Name = "previewPanel";
            this.previewPanel.Size = new System.Drawing.Size(560, 280);
            this.previewPanel.TabIndex = 2;

            // dgvSubmissions
            this.dgvSubmissions.BackgroundColor = System.Drawing.Color.White;
            this.dgvSubmissions.Location = new System.Drawing.Point(20, 395);
            this.dgvSubmissions.Name = "dgvSubmissions";
            this.dgvSubmissions.RowHeadersVisible = false;
            this.dgvSubmissions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubmissions.Size = new System.Drawing.Size(1160, 320);
            this.dgvSubmissions.TabIndex = 3;
            this.dgvSubmissions.CellClick += new DataGridViewCellEventHandler(this.DgvSubmissions_CellClick);

            // Search
            this.txtSearch.Location = new System.Drawing.Point(40, 38);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 23);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.Text = "Search by student or assignment...";

            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnFilter.FlatStyle = FlatStyle.Flat;
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(350, 35);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(90, 30);
            this.btnFilter.TabIndex = 5;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);

            // Grading Panel Controls
            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(30, 30);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(51, 15);
            this.lblStudent.Text = "Student:";
            this.cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStudent.Location = new System.Drawing.Point(30, 50);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(200, 23);
            this.cmbStudent.TabIndex = 6;

            this.lblAssignment.AutoSize = true;
            this.lblAssignment.Location = new System.Drawing.Point(260, 30);
            this.lblAssignment.Name = "lblAssignment";
            this.lblAssignment.Size = new System.Drawing.Size(71, 15);
            this.lblAssignment.Text = "Assignment:";
            this.cmbAssignment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAssignment.Location = new System.Drawing.Point(260, 50);
            this.cmbAssignment.Name = "cmbAssignment";
            this.cmbAssignment.Size = new System.Drawing.Size(200, 23);
            this.cmbAssignment.TabIndex = 7;

            this.lblMaxMarks.AutoSize = true;
            this.lblMaxMarks.Location = new System.Drawing.Point(30, 90);
            this.lblMaxMarks.Name = "lblMaxMarks";
            this.lblMaxMarks.Size = new System.Drawing.Size(65, 15);
            this.lblMaxMarks.Text = "Max Marks:";
            this.txtMaxMarks.ReadOnly = true;
            this.txtMaxMarks.Location = new System.Drawing.Point(30, 108);
            this.txtMaxMarks.Name = "txtMaxMarks";
            this.txtMaxMarks.Size = new System.Drawing.Size(100, 23);
            this.txtMaxMarks.TabIndex = 8;
            this.txtMaxMarks.Text = "100";

            this.lblMarksAwarded.AutoSize = true;
            this.lblMarksAwarded.Location = new System.Drawing.Point(160, 90);
            this.lblMarksAwarded.Name = "lblMarksAwarded";
            this.lblMarksAwarded.Size = new System.Drawing.Size(84, 15);
            this.lblMarksAwarded.Text = "Marks Awarded:";
            this.txtMarksAwarded.Location = new System.Drawing.Point(160, 108);
            this.txtMarksAwarded.Name = "txtMarksAwarded";
            this.txtMarksAwarded.Size = new System.Drawing.Size(100, 23);
            this.txtMarksAwarded.TabIndex = 9;
            this.txtMarksAwarded.TextChanged += new System.EventHandler(this.TxtMarksAwarded_TextChanged);

            this.lblPenalty.AutoSize = true;
            this.lblPenalty.Location = new System.Drawing.Point(290, 90);
            this.lblPenalty.Name = "lblPenalty";
            this.lblPenalty.Size = new System.Drawing.Size(48, 15);
            this.lblPenalty.Text = "Penalty:";
            this.txtPenalty.Location = new System.Drawing.Point(290, 108);
            this.txtPenalty.Name = "txtPenalty";
            this.txtPenalty.Size = new System.Drawing.Size(100, 23);
            this.txtPenalty.TabIndex = 10;
            this.txtPenalty.Text = "0";
            this.txtPenalty.TextChanged += new System.EventHandler(this.TxtPenalty_TextChanged);

            this.lblFinalGrade.AutoSize = true;
            this.lblFinalGrade.Location = new System.Drawing.Point(420, 90);
            this.lblFinalGrade.Name = "lblFinalGrade";
            this.lblFinalGrade.Size = new System.Drawing.Size(66, 15);
            this.lblFinalGrade.Text = "Final Grade:";
            this.txtFinalGrade.ReadOnly = true;
            this.txtFinalGrade.Location = new System.Drawing.Point(420, 108);
            this.txtFinalGrade.Name = "txtFinalGrade";
            this.txtFinalGrade.Size = new System.Drawing.Size(100, 23);
            this.txtFinalGrade.TabIndex = 11;

            this.btnSaveGrade.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSaveGrade.FlatStyle = FlatStyle.Flat;
            this.btnSaveGrade.ForeColor = System.Drawing.Color.White;
            this.btnSaveGrade.Location = new System.Drawing.Point(200, 160);
            this.btnSaveGrade.Name = "btnSaveGrade";
            this.btnSaveGrade.Size = new System.Drawing.Size(150, 40);
            this.btnSaveGrade.TabIndex = 12;
            this.btnSaveGrade.Text = "Save Grade";
            this.btnSaveGrade.UseVisualStyleBackColor = false;
            this.btnSaveGrade.Click += new System.EventHandler(this.BtnSaveGrade_Click);

            // Preview Panel
            this.txtPreview.BackColor = System.Drawing.Color.FromArgb(250, 250, 252);
            this.txtPreview.Location = new System.Drawing.Point(15, 15);
            this.txtPreview.Multiline = true;
            this.txtPreview.Name = "txtPreview";
            this.txtPreview.ReadOnly = true;
            this.txtPreview.Size = new System.Drawing.Size(530, 245);
            this.txtPreview.TabIndex = 13;

            // Add controls to panels
            this.filterPanel.Controls.Add(this.txtSearch);
            this.filterPanel.Controls.Add(this.btnFilter);

            this.gradingPanel.Controls.Add(this.lblStudent);
            this.gradingPanel.Controls.Add(this.cmbStudent);
            this.gradingPanel.Controls.Add(this.lblAssignment);
            this.gradingPanel.Controls.Add(this.cmbAssignment);
            this.gradingPanel.Controls.Add(this.lblMaxMarks);
            this.gradingPanel.Controls.Add(this.txtMaxMarks);
            this.gradingPanel.Controls.Add(this.lblMarksAwarded);
            this.gradingPanel.Controls.Add(this.txtMarksAwarded);
            this.gradingPanel.Controls.Add(this.lblPenalty);
            this.gradingPanel.Controls.Add(this.txtPenalty);
            this.gradingPanel.Controls.Add(this.lblFinalGrade);
            this.gradingPanel.Controls.Add(this.txtFinalGrade);
            this.gradingPanel.Controls.Add(this.btnSaveGrade);

            this.previewPanel.Controls.Add(this.txtPreview);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.dgvSubmissions);
            this.Controls.Add(this.previewPanel);
            this.Controls.Add(this.gradingPanel);
            this.Controls.Add(this.filterPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "GradingForm";
            this.Text = "Grading Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubmissions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}