using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmReleaseLicense : Form
    {
        readonly decimal FineFee = 50;

        clsDrivingLicense _LocalLicense;
        clsDetainedLicense _Detain;

        private static clsApplicationType applicationType = clsApplicationType.
            FindApplicationTypeByID((int)clsApplicationType.enApplicationType.eReleaseDL);
        private static decimal applicationFee = applicationType.ApplicationFee;

        public FrmReleaseLicense()
        {
            InitializeComponent();


        }
        private void LoadDetainInfoControls()
        {
            lblDetainID.Text = _Detain.DetainedLicenseID.ToString();
            string dateFormat = "dd/MM/yyyy";
            lblLicenseID.Text = _LocalLicense.LicenseID.ToString();
            lblDetainDate.Text = _Detain.DetainDate.ToString(dateFormat);
            lblFineFee.Text = FineFee.ToString();
            lblCreatedByName.Text = _Detain.CreatedByUser.UserName;
            lblApplicationFee.Text = applicationFee.ToString();
            lblTotalFee.Text = (applicationFee + FineFee).ToString();
        }
        private void _OnLicenseFound(object sender, clsDrivingLicense localLicense)
        {
            lblDetainID.Text = "N/A";
            lblApplicationID.Text = "N/A";
            llShowLicenseInfo.Enabled = false;


            _LocalLicense = localLicense;

            if (_LocalLicense == null)
            {
                MessageBox.Show("License Not Found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnReleaseLicense.Enabled = false;
                return;
            }

            llShowLicenseHistory.Enabled = true;
            llShowLicenseInfo.Enabled = true;

            ctrlDriverLicenseInfo1.LoadControls(_LocalLicense);

            _Detain = clsDetainedLicense.FindActiveDetainByLicenseID(_LocalLicense.LicenseID.Value);

            /* Logically it should be no case where License is not active and detained at the same time
             * It is Either : 
             * --> Active && Detained
             * --> Active && Not Detained
             * --> Not Active && Not Detained
             * Because Detaintion is only applied on active Licenses.
             * So No Need to check if License is Active or NOT
             */
            if (_Detain == null)
            {
                MessageBox.Show("License is Not Detained, Choose another License", "Not Eligible",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                gbDetainInfo.Enabled = false;
                btnReleaseLicense.Enabled = false;
                return;
            }

            gbDetainInfo.Enabled = true;
            btnReleaseLicense.Enabled = true;

            LoadDetainInfoControls();
        }

        private void FrmReleaseLicense_Load(object sender, EventArgs e)
        {
            ctrlFilterLicense1.LocalLicenseFound += _OnLicenseFound;
        }

        private void btnReleaseLicense_Click(object sender, EventArgs e)
        {
            _Detain.ReleasedByUser = clsGlobal.LoggedInUser;

            if (_Detain.ReleaseLicense())
            {
                MessageBox.Show($@"Driving License with ID = {_LocalLicense.LicenseID} released Successfully",
                "Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblApplicationID.Text = _Detain.ReleaseDetainedApplication.ApplicationID.ToString();
                btnReleaseLicense.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed to release License!", "Failed", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmLicenseHistory frmLicenseHistory =
                   new FrmLicenseHistory(_LocalLicense.Driver.Person.PersonID))
                frmLicenseHistory.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmDriverLicenseInfo frmDriverLicenseInfo = new FrmDriverLicenseInfo(_LocalLicense.LicenseID.Value))
                frmDriverLicenseInfo.ShowDialog();
        }
    }
}
