namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    partial class FrmLicenseHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.gbDriverLicenses = new System.Windows.Forms.GroupBox();
            this.tabCtrlDriverLicenses = new System.Windows.Forms.TabControl();
            this.tabPgLocalLicenses = new System.Windows.Forms.TabPage();
            this.lblLocalRecords = new System.Windows.Forms.Label();
            this.dgvLocalLicenses = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewLocalLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPgInterLicenses = new System.Windows.Forms.TabPage();
            this.lblInterRecords = new System.Windows.Forms.Label();
            this.dgvInternationalLicenses = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewInterLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.pbLicenseHistory = new System.Windows.Forms.PictureBox();
            this.ctrlPersonDetails1 = new DVLD_Management_System___Drivers_and_Vehicles_License_Department.ctrlPersonDetails();
            this.gbDriverLicenses.SuspendLayout();
            this.tabCtrlDriverLicenses.SuspendLayout();
            this.tabPgLocalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenses)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.tabPgInterLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).BeginInit();
            this.contextMenuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(373, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(443, 42);
            this.label1.TabIndex = 1;
            this.label1.Text = "Driving Licenses History";
            // 
            // gbDriverLicenses
            // 
            this.gbDriverLicenses.Controls.Add(this.tabCtrlDriverLicenses);
            this.gbDriverLicenses.Location = new System.Drawing.Point(12, 438);
            this.gbDriverLicenses.Name = "gbDriverLicenses";
            this.gbDriverLicenses.Size = new System.Drawing.Size(1180, 305);
            this.gbDriverLicenses.TabIndex = 3;
            this.gbDriverLicenses.TabStop = false;
            this.gbDriverLicenses.Text = "Driver Licenses History";
            // 
            // tabCtrlDriverLicenses
            // 
            this.tabCtrlDriverLicenses.Controls.Add(this.tabPgLocalLicenses);
            this.tabCtrlDriverLicenses.Controls.Add(this.tabPgInterLicenses);
            this.tabCtrlDriverLicenses.Location = new System.Drawing.Point(6, 21);
            this.tabCtrlDriverLicenses.Name = "tabCtrlDriverLicenses";
            this.tabCtrlDriverLicenses.SelectedIndex = 0;
            this.tabCtrlDriverLicenses.Size = new System.Drawing.Size(1168, 278);
            this.tabCtrlDriverLicenses.TabIndex = 0;
            // 
            // tabPgLocalLicenses
            // 
            this.tabPgLocalLicenses.Controls.Add(this.lblLocalRecords);
            this.tabPgLocalLicenses.Controls.Add(this.dgvLocalLicenses);
            this.tabPgLocalLicenses.Location = new System.Drawing.Point(4, 25);
            this.tabPgLocalLicenses.Name = "tabPgLocalLicenses";
            this.tabPgLocalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabPgLocalLicenses.Size = new System.Drawing.Size(1160, 249);
            this.tabPgLocalLicenses.TabIndex = 0;
            this.tabPgLocalLicenses.Text = "Local Licenses";
            this.tabPgLocalLicenses.UseVisualStyleBackColor = true;
            // 
            // lblLocalRecords
            // 
            this.lblLocalRecords.AutoSize = true;
            this.lblLocalRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalRecords.Location = new System.Drawing.Point(13, 214);
            this.lblLocalRecords.Name = "lblLocalRecords";
            this.lblLocalRecords.Size = new System.Drawing.Size(59, 20);
            this.lblLocalRecords.TabIndex = 1;
            this.lblLocalRecords.Text = "label2";
            // 
            // dgvLocalLicenses
            // 
            this.dgvLocalLicenses.AllowUserToAddRows = false;
            this.dgvLocalLicenses.AllowUserToDeleteRows = false;
            this.dgvLocalLicenses.AllowUserToOrderColumns = true;
            this.dgvLocalLicenses.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalLicenses.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvLocalLicenses.Location = new System.Drawing.Point(17, 19);
            this.dgvLocalLicenses.Name = "dgvLocalLicenses";
            this.dgvLocalLicenses.ReadOnly = true;
            this.dgvLocalLicenses.RowHeadersWidth = 51;
            this.dgvLocalLicenses.RowTemplate.Height = 24;
            this.dgvLocalLicenses.Size = new System.Drawing.Size(1125, 187);
            this.dgvLocalLicenses.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewLocalLicenseDetailsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 30);
            // 
            // viewLocalLicenseDetailsToolStripMenuItem
            // 
            this.viewLocalLicenseDetailsToolStripMenuItem.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.License_View_32;
            this.viewLocalLicenseDetailsToolStripMenuItem.Name = "viewLocalLicenseDetailsToolStripMenuItem";
            this.viewLocalLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.viewLocalLicenseDetailsToolStripMenuItem.Text = "View License Details";
            this.viewLocalLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.viewLocalLicenseDetailsToolStripMenuItem_Click);
            // 
            // tabPgInterLicenses
            // 
            this.tabPgInterLicenses.Controls.Add(this.lblInterRecords);
            this.tabPgInterLicenses.Controls.Add(this.dgvInternationalLicenses);
            this.tabPgInterLicenses.Location = new System.Drawing.Point(4, 25);
            this.tabPgInterLicenses.Name = "tabPgInterLicenses";
            this.tabPgInterLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabPgInterLicenses.Size = new System.Drawing.Size(1160, 249);
            this.tabPgInterLicenses.TabIndex = 1;
            this.tabPgInterLicenses.Text = "International Licenses";
            this.tabPgInterLicenses.UseVisualStyleBackColor = true;
            // 
            // lblInterRecords
            // 
            this.lblInterRecords.AutoSize = true;
            this.lblInterRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInterRecords.Location = new System.Drawing.Point(11, 214);
            this.lblInterRecords.Name = "lblInterRecords";
            this.lblInterRecords.Size = new System.Drawing.Size(59, 20);
            this.lblInterRecords.TabIndex = 3;
            this.lblInterRecords.Text = "label2";
            // 
            // dgvInternationalLicenses
            // 
            this.dgvInternationalLicenses.AllowUserToAddRows = false;
            this.dgvInternationalLicenses.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenses.AllowUserToOrderColumns = true;
            this.dgvInternationalLicenses.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvInternationalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenses.ContextMenuStrip = this.contextMenuStrip2;
            this.dgvInternationalLicenses.Location = new System.Drawing.Point(15, 19);
            this.dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            this.dgvInternationalLicenses.ReadOnly = true;
            this.dgvInternationalLicenses.RowHeadersWidth = 51;
            this.dgvInternationalLicenses.RowTemplate.Height = 24;
            this.dgvInternationalLicenses.Size = new System.Drawing.Size(1125, 187);
            this.dgvInternationalLicenses.TabIndex = 2;
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewInterLicenseDetailsToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(217, 30);
            // 
            // viewInterLicenseDetailsToolStripMenuItem
            // 
            this.viewInterLicenseDetailsToolStripMenuItem.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.License_View_32;
            this.viewInterLicenseDetailsToolStripMenuItem.Name = "viewInterLicenseDetailsToolStripMenuItem";
            this.viewInterLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.viewInterLicenseDetailsToolStripMenuItem.Text = "View License Details";
            this.viewInterLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.viewInterLicenseDetailsToolStripMenuItem_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnClose.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.icons8_close_48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1066, 749);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 54);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pbLicenseHistory
            // 
            this.pbLicenseHistory.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.PersonLicenseHistory_512;
            this.pbLicenseHistory.Location = new System.Drawing.Point(12, 128);
            this.pbLicenseHistory.Name = "pbLicenseHistory";
            this.pbLicenseHistory.Size = new System.Drawing.Size(224, 294);
            this.pbLicenseHistory.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLicenseHistory.TabIndex = 2;
            this.pbLicenseHistory.TabStop = false;
            // 
            // ctrlPersonDetails1
            // 
            this.ctrlPersonDetails1.Location = new System.Drawing.Point(231, 112);
            this.ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            this.ctrlPersonDetails1.Size = new System.Drawing.Size(970, 320);
            this.ctrlPersonDetails1.TabIndex = 0;
            // 
            // FrmLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 810);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDriverLicenses);
            this.Controls.Add(this.pbLicenseHistory);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ctrlPersonDetails1);
            this.Name = "FrmLicenseHistory";
            this.Text = "License History";
            this.Load += new System.EventHandler(this.FrmLicenseHistory_Load);
            this.gbDriverLicenses.ResumeLayout(false);
            this.tabCtrlDriverLicenses.ResumeLayout(false);
            this.tabPgLocalLicenses.ResumeLayout(false);
            this.tabPgLocalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenses)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.tabPgInterLicenses.ResumeLayout(false);
            this.tabPgInterLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).EndInit();
            this.contextMenuStrip2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlPersonDetails ctrlPersonDetails1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbLicenseHistory;
        private System.Windows.Forms.GroupBox gbDriverLicenses;
        private System.Windows.Forms.TabControl tabCtrlDriverLicenses;
        private System.Windows.Forms.TabPage tabPgLocalLicenses;
        private System.Windows.Forms.DataGridView dgvLocalLicenses;
        private System.Windows.Forms.TabPage tabPgInterLicenses;
        private System.Windows.Forms.Label lblLocalRecords;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem viewLocalLicenseDetailsToolStripMenuItem;
        private System.Windows.Forms.Label lblInterRecords;
        private System.Windows.Forms.DataGridView dgvInternationalLicenses;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem viewInterLicenseDetailsToolStripMenuItem;
    }
}