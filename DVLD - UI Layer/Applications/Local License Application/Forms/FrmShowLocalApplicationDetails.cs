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
    public partial class FrmShowLocalApplicationDetails : Form
    {
        public FrmShowLocalApplicationDetails()
        {
            InitializeComponent();
        }

        public FrmShowLocalApplicationDetails(int ldlAppID)
        {
            if (ldlAppID == -1)
            {
                _LDLApplication = new clsLocalDLApplication();
            }
            else
            {
                _LDLApplication = clsLocalDLApplication.FindLocalAppByID(ldlAppID);
            }

            InitializeComponent();

            ctrlApplicationBasicInfo1.ApplicantInfoUpdated += (s, p) =>
            {
                this.ApplicantInfoUpdated(this, p);
            };
        }

        clsLocalDLApplication _LDLApplication;
        public delegate void ApplicantInfoUpdatedEventHandler(object sender, clsPerson person);
        public ApplicantInfoUpdatedEventHandler ApplicantInfoUpdated;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadDrivingLicenseApplicationInfo()
        {
            ctrlDrivingLicenseApplicationInfo1.LoadControls(_LDLApplication);
        }
        private void _LoadApplicationBasicInfo()
        {
            ctrlApplicationBasicInfo1.LoadControls(_LDLApplication.Application);
        }
        private void FrmShowLocalApplicationDetails_Load(object sender, EventArgs e)
        {
            _LoadApplicationBasicInfo();
            _LoadDrivingLicenseApplicationInfo();
        }
    }
}
