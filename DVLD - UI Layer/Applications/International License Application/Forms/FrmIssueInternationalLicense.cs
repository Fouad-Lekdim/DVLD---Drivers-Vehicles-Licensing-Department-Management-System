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
    public partial class FrmIssueInternationalLicense : Form
    {
        clsDrivingLicense _LocalLicense;
        clsInternationalLicense _InternationalLicense;

        public event EventHandler<clsInternationalLicense> LicenseIssued;

        private void _OnLicenseIssued()
        {
            LicenseIssued?.Invoke(this, _InternationalLicense);
        }

        public FrmIssueInternationalLicense()
        {
            InitializeComponent();

        }
        private static string _EligibilityMessage(clsInternationalLicense.enEligibility eligibility)
        {
            switch (eligibility)
            {
                case clsInternationalLicense.enEligibility.eLocalLicenseNotActive:
                    return "Local License is Not Active";
                case clsInternationalLicense.enEligibility.eLocalLicenseExpired:
                    return "Local License Expired";
                case clsInternationalLicense.enEligibility.eAlreadyHasInternationalLicense:
                    return "This Driver already has an International License";
                case clsInternationalLicense.enEligibility.eWrongLicenseClass:
                    return "International License is Allowed only for License Class 3";
                default:
                    return "UKNOWN";
            }
        }
        private void btnIssueInterLicense_Click(object sender, EventArgs e)
        {
            var Saved = _InternationalLicense.Save();
            var eligibility = clsInternationalLicense.CheckEligibility(_InternationalLicense.LocalLicense);
            switch (Saved)
            {
                case clsInternationalLicense.enSaveResults.eSaved:

                    ctrlInternationalApplicationInfo1
                        .LoadInsertedIDsControls(_InternationalLicense.InternationalLicenseID.Value,
                                                 _InternationalLicense.Application.ApplicationID);
                    MessageBox.Show("International License Issued Successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _OnLicenseIssued();
                    break;

                case clsInternationalLicense.enSaveResults.eFailed:
                    MessageBox.Show("International License Failed to be issued!", "Fail",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                default:
                    if (eligibility == clsInternationalLicense.enEligibility.eAlreadyHasInternationalLicense)
                    {
                        _InternationalLicense = clsInternationalLicense.FindActiveByDriverID(_InternationalLicense.Driver.DriverID.Value);
                        ctrlInternationalApplicationInfo1.LoadControls(_InternationalLicense);
                    }

                    MessageBox.Show(_EligibilityMessage(eligibility),
                            "Not Eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }

            llShowLicenseInfo.Enabled = (eligibility == clsInternationalLicense.enEligibility.eAlreadyHasInternationalLicense
                                            || Saved == clsInternationalLicense.enSaveResults.eSaved);

            btnIssueInterLicense.Enabled = (Saved == clsInternationalLicense.enSaveResults.eFailed);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlInternationalApplicationInfo1_Load(object sender, EventArgs e)
        {

        }
        private void _OnLocalLicenseFound(object sender, clsDrivingLicense localLicense)
        {
            _LocalLicense = localLicense;

            ctrlDriverLicenseInfo1.LoadControls(_LocalLicense);

            _InternationalLicense = new clsInternationalLicense(_LocalLicense, clsGlobal.LoggedInUser);

            ctrlInternationalApplicationInfo1.LoadControls(_InternationalLicense);

            llShowLicenseHistory.Enabled = true;

            btnIssueInterLicense.Enabled = true;
        }
        private void FrmIssueInternationalLicense_Load(object sender, EventArgs e)
        {
            ctrlFilterLicense1.LocalLicenseFound += _OnLocalLicenseFound;

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmLicenseHistory frmLicenseHistory = new FrmLicenseHistory(_LocalLicense.Driver.Person.PersonID);
            frmLicenseHistory.Show();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_InternationalLicense.InternationalLicenseID == null)
                return;

            using (FrmInternationalLicenseInfo frmInternationalLicenseInfo 
                    = new FrmInternationalLicenseInfo(_InternationalLicense.InternationalLicenseID.Value))
                frmInternationalLicenseInfo.ShowDialog();
        }
    }
}
