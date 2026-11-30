using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class ctrlTakeTest : UserControl
    {
        public ctrlTakeTest()
        {
            InitializeComponent();
        }

        public void LoadInsertedTestIDControl(int testID)
        {
            this.lblTestID.Text = testID.ToString();
        }
        public void LoadControls(clsTest test)
        {
            clsLocalDLApplication localApp = test.TestAppointment.LocalApplication;
            this.lblLDLAppID.Text = localApp.LDLApplicationID.ToString();

            clsLicenseClasse licenceClass = clsLicenseClasse.FindClassByID(localApp.LicenseClassID);
            this.lblLicenseClass.Text = licenceClass.ClassName.ToString();

            clsPerson person = clsPerson.FindPersonByID(localApp.Application.PersonID);
            this.lblPersonFullName.Text = person.FullName;

            this.lblTrials.Text = test.TestAppointment.Trials.ToString();

            string formattedAppointDate = "";
            formattedAppointDate += test.TestAppointment.AppointmentDate.Day.ToString();
            formattedAppointDate += "/" + test.TestAppointment.AppointmentDate.Month.ToString();
            formattedAppointDate += "/" + test.TestAppointment.AppointmentDate.Year.ToString();

            this.lblAppointmentDate.Text = formattedAppointDate;
            this.lblFee.Text = test.TestAppointment.PaidFee.ToString();

            if (test.TestID == -1)
            {
                lblTestID.Text = "Test Not Taken Yet";
            }
            else
            {
                lblTestID.Text = test.TestID.ToString();
            }

            if (test.TestResult == clsTest.enTestResult.ePass)
            {
                rbPass.Checked = true;
                rbFail.Checked = false;
            }
            else
            {
                rbFail.Checked = true;
                rbPass.Checked = false;
            }

            this.tbNotes.Text = test.Notes;
        }

        public void LoadTestObject(ref clsTest test)
        {
            test.TestResult = (this.rbPass.Checked) ? clsTest.enTestResult.ePass : clsTest.enTestResult.eFail;
            test.TestAppointment.IsLocked = true;
        }

        private void ctrlTakeTest_Load(object sender, EventArgs e)
        {

        }
    }
}
