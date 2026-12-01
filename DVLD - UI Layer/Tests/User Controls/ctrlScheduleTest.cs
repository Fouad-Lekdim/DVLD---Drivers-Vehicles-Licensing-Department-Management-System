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
    public partial class ctrlScheduleTest : UserControl
    {
        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        clsTestAppointment _TestAppointment;
        public bool IsLocked { get; private set; } // this is usefull to have one source of truth only to be used in the form later!

        public bool IsPassedTest {  get; private set; }

        // ==> Note: testTypeID here to remove from parameters
        //public void LoadControls(clsTestAppointment testAppointment, FrmScheduleTest.enMode mode, int testTypeID)
        //{
            
        //    _TestAppointment = testAppointment;

        //    IsLocked = testAppointment.IsLocked;

        //    clsLocalDLApplication localApplication = testAppointment.LocalApplication;
            
        //    this.lblLDLAppID.Text = localApplication.LDLApplicationID.ToString();
            
        //    clsLicenseClasse licenseClass = clsLicenseClasse.FindClassByID(localApplication.LicenseClassID);
            
        //    this.lblLicenseClass.Text = licenseClass.ClassName;
            
        //    clsPerson person = clsPerson.FindPersonByID(localApplication.Application.PersonID);
            
        //    this.lblPersonFullName.Text = person.FullName;
        //    this.lblTrials.Text = testAppointment.Trials.ToString(); 
        //    this.lblFee.Text = testAppointment.TestType.Fee.ToString();
        //    this.dpTestDate.Value = testAppointment.AppointmentDate;
        //    this.lblRetakeAppFee.Text = testAppointment.RetakeApplicationFee.ToString();

        //    if (mode == FrmScheduleTest.enMode.eRetake)
        //    {
        //        gbRetakeTest.Enabled = true;

        //        this.dpTestDate.Enabled = true;
        //        this.lblUINotification.Visible = false;

        //        decimal totalFee = testAppointment.TestType.Fee + testAppointment.RetakeApplicationFee;

        //        this.lblTotalFee.Text = totalFee.ToString();
        //        this.lblRetakeTestAppID.Text = (testAppointment.RetakeTestApplication.ApplicationID != -1) ?
        //                        testAppointment.RetakeTestApplication.ApplicationID.ToString() : "N/A";

        //        this.lblUITitle.Text = "Schedule Retake Test";
        //    }

        //    if (mode == FrmScheduleTest.enMode.eViewLocked)
        //    {
        //        this.dpTestDate.Enabled = false;
        //        this.lblUITitle.Text = "Schedule Test";
        //        this.lblUINotification.Visible = true;

        //        if (testAppointment.RetakeTestApplication.ApplicationID != -1)
        //        {
        //            this.gbRetakeTest.Enabled = true;
        //            this.lblRetakeAppFee.Text = testAppointment.RetakeApplicationFee.ToString();
        //            this.lblRetakeTestAppID.Text = testAppointment.RetakeTestApplication.ApplicationID.ToString();
        //            this.lblTotalFee.Text = testAppointment.PaidFee.ToString();
        //        }
        //        else
        //        {
        //            this.gbRetakeTest.Enabled = false;
        //            this.lblRetakeAppFee.Text = testAppointment.RetakeApplicationFee.ToString();
        //            this.lblTotalFee.Text = "N/A";
        //            this.lblRetakeTestAppID.Text = "N/A";
        //        }
        //    }

        //    if (mode == FrmScheduleTest.enMode.eEdit)
        //    {
        //        this.dpTestDate.Enabled = true;
        //        this.lblUITitle.Text = "Schedule Test";
        //        this.lblUINotification.Visible = false;

        //        decimal totalFee = testAppointment.TestType.Fee + testAppointment.RetakeApplicationFee;

        //        if (testAppointment.RetakeTestApplication.ApplicationID != -1)
        //        {
        //            this.gbRetakeTest.Enabled = true;
        //            this.lblRetakeAppFee.Text = testAppointment.RetakeApplicationFee.ToString();
        //            this.lblRetakeTestAppID.Text = testAppointment.RetakeTestApplication.ApplicationID.ToString();
        //            this.lblTotalFee.Text = testAppointment.PaidFee.ToString();
        //        }
        //        else
        //        {
        //            this.gbRetakeTest.Enabled = false;
        //            this.lblRetakeAppFee.Text = testAppointment.RetakeApplicationFee.ToString();
        //            this.lblTotalFee.Text = "N/A";
        //            this.lblRetakeTestAppID.Text = "N/A";
        //        }
        //    }
        //}

        public void LoadControls(clsTestAppointment ta, FrmScheduleTest.enMode mode, int testTypeID)
        {
            _TestAppointment = ta;

            // 1. Values shared by every mode
            clsLocalDLApplication app = ta.LocalApplication;
            lblLDLAppID.Text = app.LDLApplicationID.ToString();
            lblLicenseClass.Text = clsLicenseClasse.FindClassByID(app.LicenseClassID).ClassName;
            lblPersonFullName.Text = clsPerson.FindPersonByID(app.Application.PersonID).FullName;
            lblTrials.Text = ta.Trials.ToString();
            lblFee.Text = ta.TestType.Fee.ToString("0.00");
            dpTestDate.Value = ta.AppointmentDate;

            // 2. Mode-specific state: every mode is spelled out
            switch (mode)
            {
                case FrmScheduleTest.enMode.eFirstSchedule:
                    lblUITitle.Text = "Schedule Test";
                    lblUINotification.Visible = false;
                    dpTestDate.Enabled = true;
                    _SetRetakeGroup(false);
                    break;

                case FrmScheduleTest.enMode.eRetake:
                    lblUITitle.Text = "Schedule Retake Test";
                    lblUINotification.Visible = false;
                    dpTestDate.Enabled = true;
                    _SetRetakeGroup(true);
                    lblRetakeAppFee.Text = ta.RetakeApplicationFee.ToString("0.00");
                    lblRetakeTestAppID.Text = "N/A";   // created only when saved
                    lblTotalFee.Text = (ta.TestType.Fee + ta.RetakeApplicationFee).ToString("0.00");
                    break;

                case FrmScheduleTest.enMode.eEdit:
                    lblUITitle.Text = "Schedule Test";
                    lblUINotification.Visible = false;
                    dpTestDate.Enabled = true;
                    _ShowRetakeInfoIfAny(ta);
                    break;

                case FrmScheduleTest.enMode.eViewLocked:
                    lblUITitle.Text = "Schedule Test";
                    lblUINotification.Visible = true;
                    dpTestDate.Enabled = false;
                    _ShowRetakeInfoIfAny(ta);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        // Enables/disables the retake group and resets its texts when disabled
        private void _SetRetakeGroup(bool enabled)
        {
            gbRetakeTest.Enabled = enabled;

            if (!enabled)
            {
                lblRetakeAppFee.Text = "N/A";
                lblRetakeTestAppID.Text = "N/A";
                lblTotalFee.Text = "N/A";
            }
        }

        // Shared by eEdit and eViewLocked: an existing appointment may itself have been a retake
        private void _ShowRetakeInfoIfAny(clsTestAppointment ta)
        {
            bool hasRetake = ta.RetakeTestApplication.ApplicationID != -1;
            _SetRetakeGroup(hasRetake);

            if (hasRetake)
            {
                lblRetakeAppFee.Text = ta.RetakeApplicationFee.ToString("0.00");
                lblRetakeTestAppID.Text = ta.RetakeTestApplication.ApplicationID.ToString();
                lblTotalFee.Text = (ta.TestType.Fee + ta.RetakeApplicationFee).ToString("0.00");
            }
        }

        // ==> Note: testTypeID here to remove from parameters
        public clsTestAppointment LoadTestAppointmentObject(clsTestAppointment testApp, FrmScheduleTest.enMode mode,
                                                                          int testTypeID)
        {
            /** the way the _TestAppointment is loaded depends on Mode: eFirstSchedule or eEdit **/

            _TestAppointment = testApp;

            if (_TestAppointment == null)
            {
                return new clsTestAppointment();
            }

            clsTestType testType = clsTestType.FindTestTypeByID(testTypeID);
            _TestAppointment.TestType = testType;

            _TestAppointment.AppointmentDate = dpTestDate.Value;
            _TestAppointment.IsLocked = false;
            _TestAppointment.CreatedByUser = clsGlobal.LoggedInUser;

            if (mode == FrmScheduleTest.enMode.eFirstSchedule)
            {
                if (decimal.TryParse(this.lblFee.Text, out decimal paidFee))
                {
                    _TestAppointment.PaidFee = paidFee; // PaidFee represents the Fee paid at the moment the appointment is scheduled
                                                        // If the Fee amount of the corresponding test changes in the meantime,
                                                        // the PaidFee does NOT update. That's why it's only in eFirstSchedule Mode.
                }
            }
            
            if (mode == FrmScheduleTest.enMode.eRetake)
            {
                clsTestAppointment lastTestApp = clsTestAppointment.FindLatestTestAppointmentByAppID(_TestAppointment.LocalApplication.LDLApplicationID);
                _TestAppointment.PaidFee = lastTestApp.PaidFee + lastTestApp.RetakeApplicationFee;

                var retakeApp = new clsApplication();
                retakeApp.PersonID = _TestAppointment.LocalApplication.Application.PersonID;
                clsApplicationType AppType = clsApplicationType.FindApplicationTypeByID(
                                                    (int)clsApplicationType.enApplicationType.eRetakeTest);
                retakeApp.ApplicationTypeID = AppType.ApplicationTypeID;

                // status = Completed (a retake application is paid and consumed immediately)
                retakeApp.ApplicationStatus = (int)clsApplication.enAppStatus.eCompleted;

                retakeApp.PaidFees = AppType.ApplicationFee;
                retakeApp.CreatedByUserID = clsGlobal.LoggedInUser.UserID;

                if (retakeApp.AddNewApplication())
                {
                    _TestAppointment.RetakeTestApplication = retakeApp;
                    this.lblRetakeTestAppID.Text = _TestAppointment.RetakeTestApplication.ApplicationID.ToString();
                }
                else
                {
                    MessageBox.Show("Issuing Retake Test Application is Denied", "Internal Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return new clsTestAppointment();
                }
                


            }

            return _TestAppointment;
        }
        private void ctrlScheduleTest_Load(object sender, EventArgs e)
        {

        }
    }
}
