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
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }
        
        public void LoadControls(clsDrivingLicense license)
        {
            if (license == null) return;

            clsPerson person = license.Driver.Person;
            const string dateFormat = "dd/MM/yyyy";

            lblLicenseID.Text = license.LicenseID?.ToString() ?? "N/A";
            lblClass.Text = license.LicenseClass.ClassName;
            lblDriverID.Text = license.Driver.DriverID.ToString();
            lblDriverName.Text = person.FullName;
            lblNNo.Text = person.NationalNo.ToString();
            lblGender.Text = person.Gender;
            lblBirthDate.Text = person.BirthDate.ToString(dateFormat);
            lblIssueDate.Text = license.IssueDate.ToString(dateFormat);
            lblExpirationDate.Text = license.ExpirationDate.ToString(dateFormat);
            lblIssueReason.Text = license.IssueReasonText;
            lblIsActive.Text = license.IsActive ? "Yes" : "No";
            lblNotes.Text = string.IsNullOrWhiteSpace(license.Notes) ? "No Notes" : license.Notes;
            this.pbDriverImage.Load(license.Driver.Person.ImagePath);
            lblIsDetained.Text = license.IsDetained ? "Yes" : "No";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
