namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    partial class FrmAddNewLDLApplication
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
            this.tbcNewLDLApp = new System.Windows.Forms.TabControl();
            this.tbcPagePersonInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.ctrlPersonFilter1 = new DVLD_Management_System___Drivers_and_Vehicles_License_Department.ctrlPersonFilter();
            this.ctrlPersonDetails1 = new DVLD_Management_System___Drivers_and_Vehicles_License_Department.ctrlPersonDetails();
            this.tbcPageAppInfo = new System.Windows.Forms.TabPage();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblPaidFee = new System.Windows.Forms.Label();
            this.cbLicenseClasses = new System.Windows.Forms.ComboBox();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblLocalAppID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblAddEditLDLAppTitle = new System.Windows.Forms.Label();
            this.tbcNewLDLApp.SuspendLayout();
            this.tbcPagePersonInfo.SuspendLayout();
            this.tbcPageAppInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcNewLDLApp
            // 
            this.tbcNewLDLApp.Controls.Add(this.tbcPagePersonInfo);
            this.tbcNewLDLApp.Controls.Add(this.tbcPageAppInfo);
            this.tbcNewLDLApp.Location = new System.Drawing.Point(37, 104);
            this.tbcNewLDLApp.Name = "tbcNewLDLApp";
            this.tbcNewLDLApp.SelectedIndex = 0;
            this.tbcNewLDLApp.Size = new System.Drawing.Size(1035, 590);
            this.tbcNewLDLApp.TabIndex = 0;
            // 
            // tbcPagePersonInfo
            // 
            this.tbcPagePersonInfo.Controls.Add(this.btnNext);
            this.tbcPagePersonInfo.Controls.Add(this.ctrlPersonFilter1);
            this.tbcPagePersonInfo.Controls.Add(this.ctrlPersonDetails1);
            this.tbcPagePersonInfo.Location = new System.Drawing.Point(4, 25);
            this.tbcPagePersonInfo.Name = "tbcPagePersonInfo";
            this.tbcPagePersonInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbcPagePersonInfo.Size = new System.Drawing.Size(1027, 561);
            this.tbcPagePersonInfo.TabIndex = 0;
            this.tbcPagePersonInfo.Text = "Personal info";
            this.tbcPagePersonInfo.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.icons8_forward_button_48;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.Location = new System.Drawing.Point(873, 474);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(111, 56);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Next";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // ctrlPersonFilter1
            // 
            this.ctrlPersonFilter1.Location = new System.Drawing.Point(34, 31);
            this.ctrlPersonFilter1.Name = "ctrlPersonFilter1";
            this.ctrlPersonFilter1.Size = new System.Drawing.Size(971, 94);
            this.ctrlPersonFilter1.TabIndex = 4;
            // 
            // ctrlPersonDetails1
            // 
            this.ctrlPersonDetails1.Location = new System.Drawing.Point(22, 146);
            this.ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            this.ctrlPersonDetails1.Size = new System.Drawing.Size(971, 322);
            this.ctrlPersonDetails1.TabIndex = 3;
            // 
            // tbcPageAppInfo
            // 
            this.tbcPageAppInfo.Controls.Add(this.lblCreatedBy);
            this.tbcPageAppInfo.Controls.Add(this.lblPaidFee);
            this.tbcPageAppInfo.Controls.Add(this.cbLicenseClasses);
            this.tbcPageAppInfo.Controls.Add(this.lblApplicationDate);
            this.tbcPageAppInfo.Controls.Add(this.lblLocalAppID);
            this.tbcPageAppInfo.Controls.Add(this.label6);
            this.tbcPageAppInfo.Controls.Add(this.label5);
            this.tbcPageAppInfo.Controls.Add(this.label4);
            this.tbcPageAppInfo.Controls.Add(this.label3);
            this.tbcPageAppInfo.Controls.Add(this.label2);
            this.tbcPageAppInfo.Location = new System.Drawing.Point(4, 25);
            this.tbcPageAppInfo.Name = "tbcPageAppInfo";
            this.tbcPageAppInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbcPageAppInfo.Size = new System.Drawing.Size(1027, 561);
            this.tbcPageAppInfo.TabIndex = 1;
            this.tbcPageAppInfo.Text = "Application Info";
            this.tbcPageAppInfo.UseVisualStyleBackColor = true;
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.Location = new System.Drawing.Point(362, 336);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(56, 29);
            this.lblCreatedBy.TabIndex = 9;
            this.lblCreatedBy.Text = "N/A";
            // 
            // lblPaidFee
            // 
            this.lblPaidFee.AutoSize = true;
            this.lblPaidFee.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaidFee.Location = new System.Drawing.Point(361, 281);
            this.lblPaidFee.Name = "lblPaidFee";
            this.lblPaidFee.Size = new System.Drawing.Size(56, 29);
            this.lblPaidFee.TabIndex = 8;
            this.lblPaidFee.Text = "N/A";
            // 
            // cbLicenseClasses
            // 
            this.cbLicenseClasses.FormattingEnabled = true;
            this.cbLicenseClasses.Location = new System.Drawing.Point(367, 225);
            this.cbLicenseClasses.Name = "cbLicenseClasses";
            this.cbLicenseClasses.Size = new System.Drawing.Size(300, 24);
            this.cbLicenseClasses.TabIndex = 7;
            this.cbLicenseClasses.SelectedIndexChanged += new System.EventHandler(this.cbLicenseClasses_SelectedIndexChanged);
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationDate.Location = new System.Drawing.Point(361, 163);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(149, 29);
            this.lblApplicationDate.TabIndex = 6;
            this.lblApplicationDate.Text = "dd/mm/yyyy";
            // 
            // lblLocalAppID
            // 
            this.lblLocalAppID.AutoSize = true;
            this.lblLocalAppID.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalAppID.Location = new System.Drawing.Point(361, 103);
            this.lblLocalAppID.Name = "lblLocalAppID";
            this.lblLocalAppID.Size = new System.Drawing.Size(56, 29);
            this.lblLocalAppID.TabIndex = 5;
            this.lblLocalAppID.Text = "N/A";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(151, 336);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(147, 29);
            this.label6.TabIndex = 4;
            this.label6.Text = "Created by:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(172, 281);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 29);
            this.label5.TabIndex = 3;
            this.label5.Text = "Paid Fee:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(115, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(183, 29);
            this.label4.TabIndex = 2;
            this.label4.Text = "License Class:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(87, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(211, 29);
            this.label3.TabIndex = 1;
            this.label3.Text = "Application Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "Application ID:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.icons8_save_48;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.Location = new System.Drawing.Point(950, 721);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 56);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Image = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.icons8_close_48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.Location = new System.Drawing.Point(816, 721);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(116, 56);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblAddEditLDLAppTitle
            // 
            this.lblAddEditLDLAppTitle.AutoSize = true;
            this.lblAddEditLDLAppTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddEditLDLAppTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblAddEditLDLAppTitle.Location = new System.Drawing.Point(210, 38);
            this.lblAddEditLDLAppTitle.Name = "lblAddEditLDLAppTitle";
            this.lblAddEditLDLAppTitle.Size = new System.Drawing.Size(689, 42);
            this.lblAddEditLDLAppTitle.TabIndex = 5;
            this.lblAddEditLDLAppTitle.Text = "New Local Driving License Application";
            // 
            // FrmAddNewLDLApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 801);
            this.Controls.Add(this.lblAddEditLDLAppTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbcNewLDLApp);
            this.Name = "FrmAddNewLDLApplication";
            this.Text = "Add New Local Driver License Application";
            this.Load += new System.EventHandler(this.FrmAddNewLDLApplication_Load);
            this.tbcNewLDLApp.ResumeLayout(false);
            this.tbcPagePersonInfo.ResumeLayout(false);
            this.tbcPageAppInfo.ResumeLayout(false);
            this.tbcPageAppInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcNewLDLApp;
        private System.Windows.Forms.TabPage tbcPagePersonInfo;
        private System.Windows.Forms.TabPage tbcPageAppInfo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNext;
        private ctrlPersonFilter ctrlPersonFilter1;
        private ctrlPersonDetails ctrlPersonDetails1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblAddEditLDLAppTitle;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblPaidFee;
        private System.Windows.Forms.ComboBox cbLicenseClasses;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblLocalAppID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}