using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD___Business_Layer;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmDriverLicenseInfo : Form
    {
        clsDrivingLicense _DrivingLicense;

        // the parameter to put in the contructor should be "LicenseID" before the form shouldn't know
        // about anything other than the License
        public FrmDriverLicenseInfo(int LicenseID)
        {

            _DrivingLicense = clsDrivingLicense.FindLicenseByID(LicenseID);

            InitializeComponent();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmDriverLicenseInfo_Load(object sender, EventArgs e)
        {
            if (_DrivingLicense == null)
            {
                MessageBox.Show("No license found for this application.");
                Close();
                return;
            }

            ctrlDriverLicenseInfo1.LoadControls(_DrivingLicense);
        }
    }
}
