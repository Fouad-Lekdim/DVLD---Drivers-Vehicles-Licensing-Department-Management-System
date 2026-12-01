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
    public partial class FrmVisionTestAppointment : Form
    {
        public FrmVisionTestAppointment()
        {
            InitializeComponent();
        }

        public FrmVisionTestAppointment(int ldlApplicationID, 
                                clsTestAppointment.enTestType testType)
        {

            if (ldlApplicationID != -1)
            {
                _LocalApplication = clsLocalDLApplication.FindLocalAppByID(ldlApplicationID);
            }
            else
            {
                _LocalApplication = new clsLocalDLApplication();
            }

            _TestType = testType;

            InitializeComponent();
        }

        private clsLocalDLApplication _LocalApplication;
        private clsTestAppointment.enTestType _TestType;

        public enum enMode { eFirstSchedule, eRetake }
        
        private void _RefreshTestAppointmentsList()
        {
            dataGridView1.DataSource = clsTestAppointment.GetAllTestAppointmentsByApplicationAndTestType(_LocalApplication.LDLApplicationID, (int)_TestType);
            this.lblRecords.Text = "# " + dataGridView1.RowCount.ToString() + " Records";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnScheduleTestAppointment_Click(object sender, EventArgs e)
        {
            int appID = _LocalApplication.LDLApplicationID;
            var state = clsTestAppointment.GetScheduleState(appID, (int)_TestType);

            clsTestAppointment testAppointment;
            FrmScheduleTest.enMode mode;
            
            switch (state)
            {
                case clsTestAppointment.enScheduleState.eFirstSchedule:
                    testAppointment = new clsTestAppointment();   // brand-new object, nothing to load
                    mode = FrmScheduleTest.enMode.eFirstSchedule;
                    break;

                case clsTestAppointment.enScheduleState.eRetake:
                    testAppointment = new clsTestAppointment();   // the retake is a NEW appointment, not the old one
                    mode = FrmScheduleTest.enMode.eRetake;
                    break;

                case clsTestAppointment.enScheduleState.ePending:
                    MessageBox.Show("An active Appointment already exists, Can't schedule another appointment!",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                default: // ePassed
                    MessageBox.Show("The Applicant Already Passed this Test! NOT allowed to Retake it!",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            if (testAppointment == null)
            {
                MessageBox.Show("testAppointment is NULL!",
                    "Internal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            testAppointment.LocalApplication = _LocalApplication;
            testAppointment.TestType = clsTestType.FindTestTypeByID((int)_TestType);
            FrmScheduleTest frmScheduleTest = new FrmScheduleTest(testAppointment, mode, _TestType); // <== testType here to remove

            /*//bool ActiveAppointmentExists = clsTestAppointment.IsActiveTestAppointmentExist(_LocalApplication.LDLApplicationID);
            
            //if (ActiveAppointmentExists)
            //{
            //    MessageBox.Show("An active Appointment already exists, Can't schedule another appointment!",
            //                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //bool AtLeast1TestAppScheduled = clsTestAppointment.AreScheduledTestAppointmentsExist(_LocalApplication.LDLApplicationID);

            //if (AtLeast1TestAppScheduled) // <== FIX This Later its incoherent (it should be the opposite)
            //{
            //    bool IsAllowedToRetakeTest = clsTestAppointment.IsAllowedToRetakeTest(_LocalApplication.LDLApplicationID, (int)clsTestAppointment.enTestType.eVision);

            //    if (!IsAllowedToRetakeTest)
            //    {
            //        MessageBox.Show("The Applicant Already Passed this Test! NOT allowed to Retake it!",
            //            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //}

            
            //testAppointment.LocalApplication = _LocalApplication; // <== if TestApp is Found then this line is useless! 
            //clsTestType testType = clsTestType.FindTestTypeByID((int)clsTestAppointment.enTestType.eVision);

            //if (testType == null)
            //{
            //    // This message shouldn't be in a message box because it is low level but for development purposes it's ok!
            //    MessageBox.Show("Test Type is null", "low level error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //testAppointment.TestType = testType;

            //FrmScheduleTest frmScheduleTest = new FrmScheduleTest(testAppointment);
            */

            frmScheduleTest.TestAppointmentScheduled += (s, TA) =>
            {
                _RefreshTestAppointmentsList();
            };

            frmScheduleTest.ShowDialog();
        }

        private void FrmVisionTestAppointment_Load(object sender, EventArgs e)
        {
            switch (_TestType)
            {
                case clsTestAppointment.enTestType.eVision:
                    this.lblTitle.Text = "Vision Test Appointments";
                    this.pbTestType.Image = Properties.Resources.eye;
                    //pbTestType.Load(@"C:\Users\foufo\Downloads\eye.png");
                    break;
                case clsTestAppointment.enTestType.eWritten:
                    this.lblTitle.Text = "Written Test Appointments";
                    this.pbTestType.Image = Properties.Resources.online_test;
                    //pbTestType.Load(@"C:\Users\foufo\Downloads\online-test.png");
                    break;
                case clsTestAppointment.enTestType.eStreet:
                    this.lblTitle.Text = "Street Test Appointments";
                    this.pbTestType.Image = Properties.Resources.cone;
                    //pbTestType.Load(@"C:\Users\foufo\Downloads\cone.png");
                    break;
            }

            this.pbTestType.SizeMode = PictureBoxSizeMode.Zoom;
            ctrlDrivingLicenseApplicationInfo1.LoadControls(_LocalApplication);
            ctrlApplicationBasicInfo1.LoadControls(_LocalApplication.Application);
            _RefreshTestAppointmentsList();
        }

        private void editTestAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedTAID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            clsTestAppointment testAppointment = clsTestAppointment.FindTestAppointmentByID(selectedTAID);

            var mode = testAppointment.IsLocked ? FrmScheduleTest.enMode.eViewLocked
                                   : FrmScheduleTest.enMode.eEdit;

            FrmScheduleTest frmScheduleTest = new FrmScheduleTest(testAppointment, mode, _TestType);
            frmScheduleTest.TestAppointmentScheduled += (s, TA) =>
            {
                _RefreshTestAppointmentsList();
            };

            frmScheduleTest.ShowDialog();

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedTAID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            clsTestAppointment testAppointment = clsTestAppointment.FindTestAppointmentByID(selectedTAID);

            FrmTakeTest frmTakeTest = new FrmTakeTest(testAppointment, _TestType);
            frmTakeTest.TestTaken += (s, TA) =>
            {
                _RefreshTestAppointmentsList();
            };

            frmTakeTest.ShowDialog();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedTAID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            clsTestAppointment testAppointment = clsTestAppointment.FindTestAppointmentByID(selectedTAID);

            takeTestToolStripMenuItem.Enabled = (testAppointment.IsLocked) ? false : true;
            
        }
    }
}
