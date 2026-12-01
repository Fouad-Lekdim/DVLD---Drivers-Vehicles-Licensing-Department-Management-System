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
    public partial class FrmIssueLicenseFirstTime : Form
    {

        clsDrivingLicense _DrivingLicense;
        clsLocalDLApplication _LocalApplication;

        public class ApplicationStatusEventHandler: EventArgs
        {
            public int ApplicationStatus;

            public ApplicationStatusEventHandler(int applicationStatus)
            {
                this.ApplicationStatus = applicationStatus;
            }
        }

        public event EventHandler<ApplicationStatusEventHandler> ApplicationStatusChanged;
        public FrmIssueLicenseFirstTime()
        {

            InitializeComponent();
        }

        public FrmIssueLicenseFirstTime(int localDLApplicationID)
        {
            _LocalApplication = clsLocalDLApplication.FindLocalAppByID(localDLApplicationID);

            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            
            clsDriver driver = clsDriver.FindDriverByPersonID(_LocalApplication.Application.PersonID);

            // if Driver does NOT exist create it first
            if (driver == null)
            {
                driver = new clsDriver(clsPerson.FindPersonByID(_LocalApplication.Application.PersonID),
                                       DateTime.Today,
                                       clsGlobal.LoggedInUser);
                if (!driver.Save())
                {
                    throw new ArgumentException(nameof(driver));
                }
            }

            // Load License Object
            _DrivingLicense = new clsDrivingLicense(driver,
                                                    _LocalApplication.Application,
                                                    clsLicenseClasse.FindClassByID(_LocalApplication.LicenseClassID),
                                                    clsDrivingLicense.enIssueReason.eFirstTime,
                                                    this.tbNotes.Text,
                                                    clsGlobal.LoggedInUser
                                                    );

            /*// Save the object to the database
                // -> Create clsLicense Class \
                    // * Create AddNewLicense method
                    // * Create FindLicenseByID method
                    // * Create Save method
                // -> Create clsDriver Class and clsDriverData
                    // * AddNewDriver method that is called automatically whenever a New License is issued

                // -> Create clsLicenseDate Class For Accessing and manipulating Licenses Table in DB
                // -> Call the Save() method*/
            if (_DrivingLicense.Save())
            {
                if (MessageBox.Show($@"Driving License with ID = {_DrivingLicense.LicenseID} 
                                   Issued successfully for DriverID = {driver.DriverID}", "Issue License",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information)
                    == DialogResult.OK)
                {
                    _LocalApplication.Application.ApplicationStatus = (int)clsApplication.enAppStatus.eCompleted;
                    if (_LocalApplication.Application.UpdateApplication())
                    {
                        this.ApplicationStatusChanged?.Invoke(this,
                            new ApplicationStatusEventHandler(_LocalApplication.Application.ApplicationStatus));
                    }
                    else
                    {
                        throw new Exception("Update Application status Failed");
                    }

                    this.Close();
                }
            }
            else
            {
                MessageBox.Show($@"Issueing Driving License Failed", "Issue License",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void FrmIssueLicenseFirstTime_Load(object sender, EventArgs e)
        {
            ctrlApplicationBasicInfo1.LoadControls(_LocalApplication.Application);
            ctrlDrivingLicenseApplicationInfo1.LoadControls(_LocalApplication);


        }
    }
}
