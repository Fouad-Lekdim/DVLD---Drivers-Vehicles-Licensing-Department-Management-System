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
    public partial class FrmReplacementForLostDamagedApplication : Form
    {
        clsDrivingLicense _LicenseToBeReplaced;
        clsDrivingLicense _ReplacementLicense;

        private static clsApplicationType applicationType = clsApplicationType.
                    FindApplicationTypeByID((int)clsApplicationType.enApplicationType.eRenew);
        private static decimal applicationFee = applicationType.ApplicationFee;
        public FrmReplacementForLostDamagedApplication()
        {
            InitializeComponent();
        }

        private void LoadRenewApplicationControls()
        {
            string dateFormat = "dd/MM/yyyy";
            lblApplicationDate.Text = DateTime.Now.ToString(dateFormat);
            lblApplicationFee.Text = applicationFee.ToString();
            lblOldLicenseID.Text = _LicenseToBeReplaced.LicenseID.ToString();
            lblCreatedByName.Text = _LicenseToBeReplaced.CreatedByUser.UserName;
        }
        private void _OnLicenseToBeReplacedFound(object sender, clsDrivingLicense localLicense)
        {
            lblLicenseReplaceAppID.Text = "N/A";
            lblReplacementLicenseID.Text = "N/A";
            llShowLicenseInfo.Enabled = false;

            _LicenseToBeReplaced = localLicense;

            if (_LicenseToBeReplaced == null)
            {
                MessageBox.Show("License Not Found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnIssueReplacement.Enabled = false;
                return;
            }

            llShowLicenseHistory.Enabled = true;

            btnIssueReplacement.Enabled = _LicenseToBeReplaced.IsActive;

            if (!_LicenseToBeReplaced.IsActive)
            {
                MessageBox.Show("License Not Active, Can't Replace License!", "Not Eligible",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            ctrlDriverLicenseInfo1.LoadControls(_LicenseToBeReplaced);

            LoadRenewApplicationControls();

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void FrmReplacementForLostDamagedApplication_Load(object sender, EventArgs e)
        {
            ctrlFilterLicense1.LocalLicenseFound += _OnLicenseToBeReplacedFound;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            clsApplication application = new clsApplication();

            application.ApplicationTypeID = (int)clsApplicationType.enApplicationType.eRenew;
            application.PersonID = _LicenseToBeReplaced.Driver.Person.PersonID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationStatus = (int)clsApplication.enAppStatus.eCompleted;
            application.LastStatusDate = DateTime.Now;
            application.PaidFees = applicationFee;
            application.CreatedByUserID = clsGlobal.LoggedInUser.UserID;

            _ReplacementLicense = new clsDrivingLicense(_LicenseToBeReplaced.Driver,
                                                    application,
                                                    _LicenseToBeReplaced.LicenseClass,
                                                    ((rbtnReplacementForLost.Checked) ?
                                                    clsDrivingLicense.enIssueReason.eReplacementLost
                                                    : clsDrivingLicense.enIssueReason.eReplacementDamaged),
                                                    null,
                                                    clsGlobal.LoggedInUser
                                                    );

            if (application.Save())
            {
                if (_ReplacementLicense.Save())
                {
                    MessageBox.Show($@"Driving License Replacement with ID {_ReplacementLicense.LicenseID} Issued Successfully", 
                                    "Replaced", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblLicenseReplaceAppID.Text = application.ApplicationID.ToString();
                    lblReplacementLicenseID.Text = _ReplacementLicense.LicenseID.ToString();
                    btnIssueReplacement.Enabled = false;
                    llShowLicenseInfo.Enabled = true;
                    _LicenseToBeReplaced.IsActive = false;

                    if (!_LicenseToBeReplaced.Save())
                    {
                        MessageBox.Show("Failed to disactivate Old License", "Error", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Failed to Replace License!", "Failed", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Failed to Issue Application for Replacement!", "Failed", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbtnReplacementForLost_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Lost License";
            this.Text = "Replacement For Lost License";
        }

        private void rbtnReplacementForDamaged_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Damaged License";
            this.Text = "Replacement For Damaged License";
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmDriverLicenseInfo frmDriverLicenseInfo = new FrmDriverLicenseInfo(_ReplacementLicense.LicenseID.Value))
                frmDriverLicenseInfo.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmLicenseHistory frmLicenseHistory = 
                new FrmLicenseHistory(_LicenseToBeReplaced.Driver.Person.PersonID))
                frmLicenseHistory.ShowDialog();
        }
    }
}
