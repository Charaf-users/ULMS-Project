using System.Windows.Forms;

namespace ULMS_Project.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.RadioButton rbXML, rbJSON, rbPDF;
        private System.Windows.Forms.Button btnGenerateReport, btnExportXML, btnExportJSON, btnPrintPreview;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Panel controlPanel, previewPanel;
        private System.Windows.Forms.Label lblReportType, lblExportFormat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.controlPanel = new System.Windows.Forms.Panel();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.rbXML = new System.Windows.Forms.RadioButton();
            this.rbJSON = new System.Windows.Forms.RadioButton();
            this.rbPDF = new System.Windows.Forms.RadioButton();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnExportXML = new System.Windows.Forms.Button();
            this.btnExportJSON = new System.Windows.Forms.Button();
            this.btnPrintPreview = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblReportType = new System.Windows.Forms.Label();
            this.lblExportFormat = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.SuspendLayout();

            // controlPanel
            this.controlPanel.BackColor = System.Drawing.Color.White;
            this.controlPanel.Location = new System.Drawing.Point(20, 20);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(1160, 180);
            this.controlPanel.TabIndex = 0;

            // previewPanel
            this.previewPanel.BackColor = System.Drawing.Color.White;
            this.previewPanel.Location = new System.Drawing.Point(20, 215);
            this.previewPanel.Name = "previewPanel";
            this.previewPanel.Size = new System.Drawing.Size(1160, 500);
            this.previewPanel.TabIndex = 1;

            // dgvPreview
            this.dgvPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvPreview.Location = new System.Drawing.Point(35, 230);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.RowHeadersVisible = false;
            this.dgvPreview.RowTemplate.Height = 30;
            this.dgvPreview.Size = new System.Drawing.Size(1130, 470);
            this.dgvPreview.TabIndex = 2;

            // Labels and Controls
            this.lblReportType.AutoSize = true;
            this.lblReportType.Location = new System.Drawing.Point(40, 30);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(74, 15);
            this.lblReportType.TabIndex = 3;
            this.lblReportType.Text = "Report Type:";

            this.cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReportType.Location = new System.Drawing.Point(40, 50);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(350, 25);
            this.cmbReportType.TabIndex = 4;

            this.lblExportFormat.AutoSize = true;
            this.lblExportFormat.Location = new System.Drawing.Point(40, 90);
            this.lblExportFormat.Name = "lblExportFormat";
            this.lblExportFormat.Size = new System.Drawing.Size(83, 15);
            this.lblExportFormat.TabIndex = 5;
            this.lblExportFormat.Text = "Export Format:";

            this.rbXML.AutoSize = true;
            this.rbXML.Checked = true;
            this.rbXML.Location = new System.Drawing.Point(40, 110);
            this.rbXML.Name = "rbXML";
            this.rbXML.Size = new System.Drawing.Size(46, 19);
            this.rbXML.TabIndex = 6;
            this.rbXML.TabStop = true;
            this.rbXML.Text = "XML";
            this.rbXML.UseVisualStyleBackColor = true;

            this.rbJSON.AutoSize = true;
            this.rbJSON.Location = new System.Drawing.Point(110, 110);
            this.rbJSON.Name = "rbJSON";
            this.rbJSON.Size = new System.Drawing.Size(53, 19);
            this.rbJSON.TabIndex = 7;
            this.rbJSON.Text = "JSON";
            this.rbJSON.UseVisualStyleBackColor = true;

            this.rbPDF.AutoSize = true;
            this.rbPDF.Location = new System.Drawing.Point(180, 110);
            this.rbPDF.Name = "rbPDF";
            this.rbPDF.Size = new System.Drawing.Size(46, 19);
            this.rbPDF.TabIndex = 8;
            this.rbPDF.Text = "PDF";
            this.rbPDF.UseVisualStyleBackColor = true;

            // Buttons
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(52, 102, 152);
            this.btnGenerateReport.FlatStyle = FlatStyle.Flat;
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(40, 150);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(140, 38);
            this.btnGenerateReport.TabIndex = 9;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.BtnGenerateReport_Click);

            this.btnExportXML.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnExportXML.FlatStyle = FlatStyle.Flat;
            this.btnExportXML.ForeColor = System.Drawing.Color.White;
            this.btnExportXML.Location = new System.Drawing.Point(200, 150);
            this.btnExportXML.Name = "btnExportXML";
            this.btnExportXML.Size = new System.Drawing.Size(100, 38);
            this.btnExportXML.TabIndex = 10;
            this.btnExportXML.Text = "Export XML";
            this.btnExportXML.UseVisualStyleBackColor = false;
            this.btnExportXML.Click += new System.EventHandler(this.BtnExportXML_Click);

            this.btnExportJSON.BackColor = System.Drawing.Color.FromArgb(237, 108, 2);
            this.btnExportJSON.FlatStyle = FlatStyle.Flat;
            this.btnExportJSON.ForeColor = System.Drawing.Color.White;
            this.btnExportJSON.Location = new System.Drawing.Point(310, 150);
            this.btnExportJSON.Name = "btnExportJSON";
            this.btnExportJSON.Size = new System.Drawing.Size(100, 38);
            this.btnExportJSON.TabIndex = 11;
            this.btnExportJSON.Text = "Export JSON";
            this.btnExportJSON.UseVisualStyleBackColor = false;
            this.btnExportJSON.Click += new System.EventHandler(this.BtnExportJSON_Click);

            this.btnPrintPreview.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.btnPrintPreview.FlatStyle = FlatStyle.Flat;
            this.btnPrintPreview.ForeColor = System.Drawing.Color.White;
            this.btnPrintPreview.Location = new System.Drawing.Point(420, 150);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(120, 38);
            this.btnPrintPreview.TabIndex = 12;
            this.btnPrintPreview.Text = "Print Preview";
            this.btnPrintPreview.UseVisualStyleBackColor = false;
            this.btnPrintPreview.Click += new System.EventHandler(this.BtnPrintPreview_Click);

            // Progress Bar
            this.progressBar.Location = new System.Drawing.Point(600, 40);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(300, 23);
            this.progressBar.TabIndex = 13;
            this.progressBar.Visible = false;

            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(600, 70);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(0, 15);
            this.lblProgress.TabIndex = 14;
            this.lblProgress.Visible = false;

            // Add controls to controlPanel
            this.controlPanel.Controls.Add(this.lblReportType);
            this.controlPanel.Controls.Add(this.cmbReportType);
            this.controlPanel.Controls.Add(this.lblExportFormat);
            this.controlPanel.Controls.Add(this.rbXML);
            this.controlPanel.Controls.Add(this.rbJSON);
            this.controlPanel.Controls.Add(this.rbPDF);
            this.controlPanel.Controls.Add(this.btnGenerateReport);
            this.controlPanel.Controls.Add(this.btnExportXML);
            this.controlPanel.Controls.Add(this.btnExportJSON);
            this.controlPanel.Controls.Add(this.btnPrintPreview);
            this.controlPanel.Controls.Add(this.progressBar);
            this.controlPanel.Controls.Add(this.lblProgress);

            // previewPanel
            this.previewPanel.Controls.Add(this.dgvPreview);

            // ReportsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.previewPanel);
            this.Controls.Add(this.controlPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReportsForm";
            this.Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.ResumeLayout(false);
        }
    }
}