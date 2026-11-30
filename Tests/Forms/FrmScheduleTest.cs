using DVLD___Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Management_System___Drivers_and_Vehicles_License_Department
{
    public partial class FrmScheduleTest : Form
    {
        public FrmScheduleTest()
        {
            InitializeComponent();
        }

        public FrmScheduleTest(clsTestAppointment testAppointment, enMode mode, clsTestAppointment.enTestType testType)
        {
            _TestAppointment = testAppointment;

            _Mode = mode;

            _TestType = testType;

            InitializeComponent();
        }

        clsTestAppointment.enTestType _TestType;

        clsTestAppointment _TestAppointment;
        public delegate void TestAppointmentScheduledEventHandler(object sender, clsTestAppointment testAppointment);
        public TestAppointmentScheduledEventHandler TestAppointmentScheduled;

        public enum enMode { eFirstSchedule, eRetake, eEdit, eViewLocked }
        private enMode _Mode;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmScheduleTest_Load(object sender, EventArgs e)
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
            ctrlScheduleTest1.LoadControls(_TestAppointment, _Mode, (int)_TestType);
            

            if (_Mode == enMode.eViewLocked)
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }

            //if (ctrlScheduleTest1.IsLocked && ctrlScheduleTest1.IsPassedTest)
            //{
            //    btnSave.Enabled = false;
            //}
            //else
            //{
            //    btnSave.Enabled = true;
            //}
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            _TestAppointment = ctrlScheduleTest1.LoadTestAppointmentObject(_TestAppointment, _Mode, (int)_TestType);

            if (_Mode == enMode.eRetake && _TestAppointment.RetakeTestApplication.ApplicationID == -1)
            {
                return;
            }

            if (_TestAppointment.Save())
            {
                MessageBox.Show("TestAppointment Successfully Scheduled", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Failed to Schedule Test Appointment", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            TestAppointmentScheduled?.Invoke(this, _TestAppointment);
        }

        private void gbTestType_Enter(object sender, EventArgs e)
        {

        }
    }
}
