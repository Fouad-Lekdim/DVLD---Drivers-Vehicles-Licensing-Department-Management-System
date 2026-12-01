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
    public partial class ctrlInternationalApplicationInfo : UserControl
    {

        public ctrlInternationalApplicationInfo()
        {
            InitializeComponent();
        }

        private void gbInternationalApplication_Enter(object sender, EventArgs e)
        {

        }

        public void LoadControls(clsInternationalLicense interLicense)
        {
            string dateFormat = "dd/MM/yyyy";

            // In case the international License already exists in database
            if (interLicense.InternationalLicenseID != null)
            {
                lblInterLicenseID.Text = interLicense.InternationalLicenseID.ToString();
                lblApplicationID.Text = interLicense.Application.ApplicationID.ToString();
            }
            else
            {
                lblInterLicenseID.Text = "N/A";
                lblApplicationID.Text = "N/A";
            }

            lblApplicationDate.Text = interLicense.Application.ApplicationDate.ToString(dateFormat);
            lblIssueDate.Text = interLicense.IssueDate.ToString(dateFormat);
            lblPaidFees.Text = interLicense.Application.PaidFees.ToString();
            lblLocalLicenseID.Text = interLicense.LocalLicense.LicenseID.ToString();
            lblExpirationDate.Text = interLicense.ExpirationDate.ToString(dateFormat);
            lblCreatedByName.Text = interLicense.CreatedByUser.UserName.ToString();
        }

        public void LoadInsertedIDsControls(int interLicenseID, int applicationID)
        {
            lblInterLicenseID.Text = interLicenseID.ToString();
            lblApplicationID.Text = applicationID.ToString();
        }
        private void ctrlInternationalApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
