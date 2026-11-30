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
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public void LoadControls(clsInternationalLicense internationalLicense)
        {
            string dateFormat = "dd/MM/yyyy";

            lblDriverName.Text = internationalLicense.Driver.Person.FullName;
            lblInternationalLicenseID.Text = internationalLicense.InternationalLicenseID.ToString();
            lblLocalLicenseID.Text = internationalLicense.LocalLicense.LicenseID.ToString();
            lblNNo.Text = internationalLicense.Driver.Person.NationalNo.ToString();
            lblGender.Text = internationalLicense.Driver.Person.Gender.ToString();
            lblIssueDate.Text = internationalLicense.IssueDate.ToString(dateFormat);
            lblApplicationID.Text = internationalLicense.Application.ApplicationID.ToString();
            lblIsActive.Text = (internationalLicense.IsActive) ? "Yes" : "No";
            lblBirthDate.Text = internationalLicense.Driver.Person.BirthDate.ToString(dateFormat);
            lblDriverID.Text = internationalLicense.Driver.DriverID.ToString();
            lblExpirationDate.Text = internationalLicense.ExpirationDate.ToString(dateFormat);
            pbDriverImage.Load(internationalLicense.Driver.Person.ImagePath);

        }
    }
}
