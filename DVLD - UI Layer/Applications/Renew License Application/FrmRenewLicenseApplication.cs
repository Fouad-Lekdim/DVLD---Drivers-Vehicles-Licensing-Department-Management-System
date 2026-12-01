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
    public partial class FrmRenewLicenseApplication : Form
    {
        clsDrivingLicense _LocalLicense;
        clsDrivingLicense _RenewedLicense;

        private static clsApplicationType applicationType = clsApplicationType.
                            FindApplicationTypeByID((int)clsApplicationType.enApplicationType.eRenew);
        private static decimal applicationFee = applicationType.ApplicationFee;

        public FrmRenewLicenseApplication()
        {
            InitializeComponent();
        }

        private void LoadRenewApplicationControls()
        {
            string dateFormat = "dd/MM/yyyy";
            lblApplicationDate.Text = DateTime.Now.ToString(dateFormat);
            lblApplicationFee.Text = applicationFee.ToString();
            lblLicenseFee.Text = _LocalLicense.PaidFee.ToString();
            lblIssueDate.Text = DateTime.Now.ToString(dateFormat);
            lblOldLicenseID.Text = _LocalLicense.LicenseID.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(_LocalLicense.LicenseClass.ValidityLength).ToString(dateFormat);
            lblCreatedByName.Text = _LocalLicense.CreatedByUser.UserName;
            lblTotalFee.Text = (_LocalLicense.PaidFee + applicationFee).ToString();
        }

        private void _OnLicenseFound(object sender, clsDrivingLicense localLicense)
        {
            _LocalLicense = localLicense;

            if (_LocalLicense == null)
            {
                MessageBox.Show("License Not Found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnRenewLicense.Enabled = false;
                return;
            }

            btnRenewLicense.Enabled = (_LocalLicense.IsExpired && _LocalLicense.IsActive);

            if (!_LocalLicense.IsExpired)
            {
                MessageBox.Show("License Not Expired Yet, Can't Renew License!", "Not Eligible", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            if (!_LocalLicense.IsActive)
            {
                MessageBox.Show("License Not Active, Can't Renew License!", "Not Eligible",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            ctrlDriverLicenseInfo1.LoadControls(_LocalLicense);

            LoadRenewApplicationControls();

        }
        private void FrmRenewLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlFilterLicense1.LocalLicenseFound += _OnLicenseFound;
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            clsApplication application = new clsApplication();

            application.ApplicationTypeID = (int)clsApplicationType.enApplicationType.eRenew;
            application.PersonID = _LocalLicense.Driver.Person.PersonID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationStatus = (int)clsApplication.enAppStatus.eCompleted;
            application.LastStatusDate = DateTime.Now;
            application.PaidFees = applicationFee;
            application.CreatedByUserID = clsGlobal.LoggedInUser.UserID;

            _RenewedLicense = new clsDrivingLicense(_LocalLicense.Driver, 
                                                    application, 
                                                    _LocalLicense.LicenseClass,
                                                    clsDrivingLicense.enIssueReason.eRenew,
                                                    tbNotes.Text,
                                                    clsGlobal.LoggedInUser
                                                    );

            if (application.Save())
            {
                if (_RenewedLicense.Save())
                {
                    MessageBox.Show($@"Driving License renewed with ID {_RenewedLicense.LicenseID}", "Renewed",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblRenewLicenseAppID.Text = application.ApplicationID.ToString();
                    lblRenewLicenseID.Text = _RenewedLicense.LicenseID.ToString();
                    btnRenewLicense.Enabled = false;

                    _LocalLicense.IsActive = false;

                    if (!_LocalLicense.Save())
                    {
                        MessageBox.Show("Failed to disactivate Old License", "Error", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Failed to Renew License!", "Failed", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Failed to Issue Application!", "Failed", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
