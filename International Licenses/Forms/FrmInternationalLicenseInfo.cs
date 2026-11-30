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
    public partial class FrmInternationalLicenseInfo : Form
    {
        clsInternationalLicense _InternationalLicense;
        public FrmInternationalLicenseInfo(int internationalLicenseID)
        {

            InitializeComponent();

            _InternationalLicense = clsInternationalLicense.FindInternationalLicenseByID(internationalLicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlInternationalLicenseInfo1.LoadControls(_InternationalLicense);
        }
    }
}
