using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        private int? _LDLApplicationID;   // null = nothing loaded yet

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadControls(clsLocalDLApplication ldlApplication)
        {
            if (ldlApplication == null) return;

            _LDLApplicationID = ldlApplication.LDLApplicationID;

            clsLicenseClasse licenseClass = clsLicenseClasse.FindClassByID(ldlApplication.LicenseClassID);

            lblLDLAppID.Text = ldlApplication.LDLApplicationID.ToString();
            lblLicenseClass.Text = licenseClass.ClassName;
            lblPassedTests.Text = ldlApplication.PassedTests + "/3";
            linkLblShowLicenseInfo.Enabled = ldlApplication.Application.ApplicationStatus
                                             == (int)clsApplication.enAppStatus.eCompleted;
        }

        private void linkLblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_LDLApplicationID == null) return;

            int? licensID = clsDrivingLicense.FindLicenseByApplicationID(_LDLApplicationID.Value).LicenseID;

            if (licensID == null)
            {
                MessageBox.Show("No license has been issued for this application yet.");
                return;
            }

            using (var frm = new FrmDriverLicenseInfo(licensID.Value))
                frm.ShowDialog();
        }
    }
}
