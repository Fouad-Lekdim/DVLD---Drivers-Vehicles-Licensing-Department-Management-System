using DVLD___DataAccess_Layer;
using System;
using System.Data;

namespace DVLD___Business_Layer
{
    public class clsTestAppointment
    {
        public int TestAppointmentID { get; set; }
        public clsLocalDLApplication LocalApplication { get; set; }
        public clsTestType TestType { get; set; }
        public DateTime AppointmentDate { get; set; }
        public bool IsLocked { get; set; }
        public decimal PaidFee { get; set; }
        public clsUser CreatedByUser { get; set; }
        public clsApplication RetakeTestApplication { get; set; }

        public int Trials {
            get
            {
                return clsTestAppointmentsData.GetTestTrials(this.LocalApplication.LDLApplicationID, this.TestType.ID);
            }
        }

        public decimal RetakeApplicationFee
        {
            get
            {
                clsApplicationType AppType = clsApplicationType.FindApplicationTypeByID((int)clsApplicationType.enApplicationType.eRetakeTest);
                return AppType.ApplicationFee;
            }
        }

        // snScheduleState describes the situation around the applicant
        public enum enScheduleState { eFirstSchedule, eRetake, ePending, ePassed }

        // enMode to check whether the testappointment is saved in DB or not!
        public enum enMode { eAddNew, eEdit }
        private enMode _Mode;

        public enum enTestType { eVision = 1, eWritten = 11, eStreet = 13 };

        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.LocalApplication = new clsLocalDLApplication();
            this.TestType = new clsTestType();
            this.AppointmentDate = DateTime.Now;
            this.IsLocked = false;
            this.PaidFee = -1;
            this.CreatedByUser = new clsUser();
            this.RetakeTestApplication = new clsApplication();

            _Mode = enMode.eAddNew;
        }

        public bool AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentsData.InsertNewTestAppointments(this.LocalApplication.LDLApplicationID,
                                                this.TestType.ID, this.AppointmentDate, this.IsLocked, this.PaidFee,
                                                this.CreatedByUser.UserID, this.RetakeTestApplication.ApplicationID);

            return this.TestAppointmentID != -1;
        }

        public static enScheduleState GetScheduleState(int ldlApplicationID, int testTypeID)
        {
            clsTestAppointment lastTA = FindLatestTestAppointmentByAppID(ldlApplicationID);

            // no history, or the latest appointment belongs to a previous test type
            if (lastTA.TestAppointmentID == -1 || lastTA.TestType.ID != testTypeID)
                return enScheduleState.eFirstSchedule;

            if (!lastTA.IsLocked)
                return enScheduleState.ePending;

            clsTest test = clsTest.FindTestByTestAppID(lastTA.TestAppointmentID);
            return test.TestResult == clsTest.enTestResult.ePass
                ? enScheduleState.ePassed
                : enScheduleState.eRetake;
        }

        public static DataTable GetAllTestAppointmentsByApplication(int localApplicationID)
        {
            return clsTestAppointmentsData.GetAllTestAppointmentsByApplicationFromDB(localApplicationID);
        }

        public static DataTable GetAllTestAppointmentsByApplicationAndTestType(int localApplicationID, int TestTypeID)
        {
            return clsTestAppointmentsData.GetAllTestAppointmentsByApplicationAndTestTypeFromDB(localApplicationID, TestTypeID);
        }

        public static bool AreScheduledTestAppointmentsExist(int localApplicationID)
        {
            return (!clsTestAppointmentsData.IsTestAppointmentsTableEmpty(localApplicationID));
        }

        public static bool IsActiveTestAppointmentExist(int localApplicationID)
        {
            return clsTestAppointmentsData.IsActiveTestAppointmentExistByApplication(localApplicationID);
        }

        public static bool IsAllowedToRetakeTest(int localApplicationID, int testTypeID)
        {
            return clsTestAppointmentsData.IsAllowedToRetakeTest(localApplicationID, testTypeID);
        }

        public static clsTestAppointment FindTestAppointmentByID(int TestAppointmentID)
        {
            int LDLApplicationID = -1, TestTypeID = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            bool IsLocked = false;
            decimal PaidFee = -1;
            DateTime AppointmentDate = DateTime.Now;

            if (clsTestAppointmentsData.GetTestAppointmentByID(TestAppointmentID, ref LDLApplicationID, ref TestTypeID,
                ref AppointmentDate, ref IsLocked, ref PaidFee, ref CreatedByUserID, ref RetakeTestApplicationID))
            {
                clsTestAppointment testAppointment = new clsTestAppointment();

                testAppointment.TestAppointmentID = TestAppointmentID;
                testAppointment.LocalApplication = clsLocalDLApplication.FindLocalAppByID(LDLApplicationID);
                testAppointment.TestType = clsTestType.FindTestTypeByID(TestTypeID);
                testAppointment.AppointmentDate = AppointmentDate;
                testAppointment.IsLocked = IsLocked;

                testAppointment.PaidFee = PaidFee;
                testAppointment.CreatedByUser = clsUser.FindUserByID(CreatedByUserID);

                if (RetakeTestApplicationID != -1)
                {
                    testAppointment.RetakeTestApplication = clsApplication.FindApplicationByID(RetakeTestApplicationID);
                }

                testAppointment._Mode = enMode.eEdit;

                return testAppointment;   
            }

            return new clsTestAppointment();
        }

        public static clsTestAppointment FindLatestTestAppointmentByAppID(int LDLApplicationID)
        {
            int TestAppointmentID = -1, TestTypeID = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            bool IsLocked = false;
            decimal PaidFee = -1;
            DateTime AppointmentDate = DateTime.Now;

            if (clsTestAppointmentsData.GetLatestTestAppointmentByAppID(LDLApplicationID, ref TestAppointmentID, ref TestTypeID,
                ref AppointmentDate, ref IsLocked, ref PaidFee, ref CreatedByUserID, ref RetakeTestApplicationID))
            {
                clsTestAppointment testAppointment = new clsTestAppointment();

                testAppointment.TestAppointmentID = TestAppointmentID;
                testAppointment.LocalApplication = clsLocalDLApplication.FindLocalAppByID(LDLApplicationID);
                testAppointment.TestType = clsTestType.FindTestTypeByID(TestTypeID);
                testAppointment.AppointmentDate = AppointmentDate;
                testAppointment.IsLocked = IsLocked;
                testAppointment.PaidFee = PaidFee;
                testAppointment.CreatedByUser = clsUser.FindUserByID(CreatedByUserID);

                if (RetakeTestApplicationID != -1)
                {
                    testAppointment.RetakeTestApplication = clsApplication.FindApplicationByID(RetakeTestApplicationID);
                }

                testAppointment._Mode = enMode.eEdit;

                return testAppointment;
            }

            return new clsTestAppointment();
        }

        public bool UpdateTestAppointment()
        {
            return clsTestAppointmentsData.UpdateTestAppointmentDate(this.TestAppointmentID, this.AppointmentDate, this.IsLocked);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.eAddNew:
                    if (this.AddNewTestAppointment())
                    {
                        _Mode = enMode.eEdit;
                        return true;
                    }
                    return false;
                case enMode.eEdit:
                    if (this.UpdateTestAppointment())
                    {
                        return true;
                    }
                    return false;
                default: 
                    return false;
            }
        }
    }
}
