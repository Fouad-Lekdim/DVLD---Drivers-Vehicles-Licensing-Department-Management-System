namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    partial class ctrlFilterLicense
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbFilterLicense = new System.Windows.Forms.GroupBox();
            this.btnFindLicense = new System.Windows.Forms.Button();
            this.tbFilterLicense = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbFilterLicense.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbFilterLicense
            // 
            this.gbFilterLicense.Controls.Add(this.btnFindLicense);
            this.gbFilterLicense.Controls.Add(this.tbFilterLicense);
            this.gbFilterLicense.Controls.Add(this.label1);
            this.gbFilterLicense.Location = new System.Drawing.Point(7, 3);
            this.gbFilterLicense.Name = "gbFilterLicense";
            this.gbFilterLicense.Size = new System.Drawing.Size(564, 100);
            this.gbFilterLicense.TabIndex = 0;
            this.gbFilterLicense.TabStop = false;
            this.gbFilterLicense.Text = "Filter License";
            // 
            // btnFindLicense
            // 
            this.btnFindLicense.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFindLicense.BackgroundImage = global::DVLD_Management_System___Drivers_and_Vehicles_License_Department.Properties.Resources.Driver_License_Card_and_Binoculars;
            this.btnFindLicense.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnFindLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindLicense.Location = new System.Drawing.Point(322, 29);
            this.btnFindLicense.Name = "btnFindLicense";
            this.btnFindLicense.Size = new System.Drawing.Size(75, 54);
            this.btnFindLicense.TabIndex = 2;
            this.btnFindLicense.UseVisualStyleBackColor = false;
            this.btnFindLicense.Click += new System.EventHandler(this.btnFindLicense_Click);
            // 
            // tbFilterLicense
            // 
            this.tbFilterLicense.Location = new System.Drawing.Point(154, 45);
            this.tbFilterLicense.Name = "tbFilterLicense";
            this.tbFilterLicense.Size = new System.Drawing.Size(125, 22);
            this.tbFilterLicense.TabIndex = 1;
            this.tbFilterLicense.TextChanged += new System.EventHandler(this.tbFilterLicense_TextChanged);
            this.tbFilterLicense.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbFilterLicense_KeyPress);
            this.tbFilterLicense.Leave += new System.EventHandler(this.tbFilterLicense_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "License ID:";
            // 
            // ctrlFilterLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbFilterLicense);
            this.Name = "ctrlFilterLicense";
            this.Size = new System.Drawing.Size(579, 112);
            this.Load += new System.EventHandler(this.ctrlFilterLicense_Load);
            this.gbFilterLicense.ResumeLayout(false);
            this.gbFilterLicense.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbFilterLicense;
        private System.Windows.Forms.TextBox tbFilterLicense;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFindLicense;
    }
}
