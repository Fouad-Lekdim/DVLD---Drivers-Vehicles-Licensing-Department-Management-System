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
using static DVLD___Business_Layer.clsTestAppointment;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmTakeTest : Form
    {
        public FrmTakeTest()
        {
            InitializeComponent();
        }

        public FrmTakeTest(clsTestAppointment testAppointment, clsTestAppointment.enTestType testType)
        {
            _Test = new clsTest();
            _Test.TestAppointment = testAppointment;

            _TestType = testType;

            InitializeComponent();
        }

        clsTest _Test;
        clsTestAppointment.enTestType _TestType;

        public delegate void TestTakenEventHandler(object sender, clsTest test);
        public TestTakenEventHandler TestTaken;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlTakeTest1_Load(object sender, EventArgs e)
        {

        }

        private void FrmTakeTest_Load(object sender, EventArgs e)
        {
            switch (_TestType)
            {
                case clsTestAppointment.enTestType.eVision:
                    this.gbTestType.Text = "Vision Test";
                    this.pbTestType.Image = Properties.Resources.eye;
                    break;
                case clsTestAppointment.enTestType.eWritten:
                    this.gbTestType.Text = "Written Test";
                    this.pbTestType.Image = Properties.Resources.online_test;
                    break;
                case clsTestAppointment.enTestType.eStreet:
                    this.gbTestType.Text = "Street Test";
                    this.pbTestType.Image = Properties.Resources.cone;
                    break;
            }

            this.pbTestType.SizeMode = PictureBoxSizeMode.Zoom;
            // Load Controls
            ctrlTakeTest1.LoadControls(_Test);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Load the Test Object
            // 2. Insert the Test info into DB
            // 3. Lock associated appointment
            // 4. update the caller form through Event.
            ctrlTakeTest1.LoadTestObject(ref _Test);
            _Test.CreatedByUser = clsGlobal.LoggedInUser;

            if (_Test.Save())
            {
                MessageBox.Show("Test Results Successfully Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ctrlTakeTest1.LoadInsertedTestIDControl(_Test.TestID);
            }
            else
            {
                MessageBox.Show("Failed to Schedule Test Results", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            TestTaken?.Invoke(this, _Test);
        }
    }
}
