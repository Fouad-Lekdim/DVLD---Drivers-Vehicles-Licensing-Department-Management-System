using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class ctrlFilterLicense : UserControl
    {
        clsDrivingLicense _DrivingLicense;
        public event EventHandler<clsDrivingLicense> LocalLicenseFound;
        public ctrlFilterLicense()
        {
            InitializeComponent();
        }

        // ctrlFilterLicense: no eligibility knowledge
        private void btnFindLicense_Click(object sender, EventArgs e)
        {

            _DrivingLicense = clsDrivingLicense.FindLicenseByID(Convert.ToInt32(tbFilterLicense.Text));

            if (_DrivingLicense == null)
            {
                MessageBox.Show("local driving License not Found!", "Not Found", MessageBoxButtons.OK
                    , MessageBoxIcon.Exclamation);
                return;
            }

            // Checking elegibility here is wrong because it is not the job of the user control
            // And this user control can be used by different Screens 
            // So making it depend on specific screen is conceptially wrong
            /*var elegibility = clsInternationalLicense.CheckEligibility(_DrivingLicense);
            if (elegibility != clsInternationalLicense.enEligibility.eEligible)
            {
                MessageBox.Show(FrmIssueInternationalLicense.EligibilityMessage(elegibility), 
                    "Not Eligible", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }*/

            LocalLicenseFound?.Invoke(this, _DrivingLicense);
        }

        public clsDrivingLicense GetDrivingLicense()
        {
            return _DrivingLicense;
        }

        private void tbFilterLicense_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allow digits and control keys (Backspace, Delete, Ctrl+C/V...)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;   // swallow the key
        }

        private void ctrlFilterLicense_Load(object sender, EventArgs e)
        {
            btnFindLicense.Enabled = false;
        }

        private void tbFilterLicense_Leave(object sender, EventArgs e)
        {

        }

        private void tbFilterLicense_TextChanged(object sender, EventArgs e)
        {
            btnFindLicense.Enabled = !string.IsNullOrEmpty(tbFilterLicense.Text);
        }
    }
}
