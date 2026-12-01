using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___Business_Layer
{
    public class clsTest
    {
        public int TestID { get; set; }
        public clsTestAppointment TestAppointment { get; set; }
        public enTestResult TestResult { get; set; }
        public string Notes { get; set; }
        public clsUser CreatedByUser { get; set; }

        public enum enTestResult { eFail = 0, ePass = 1}

        public enum enMode { eTake, eEdit }

        private enMode _Mode;

        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointment = new clsTestAppointment();
            this.TestResult = enTestResult.eFail;
            this.Notes = string.Empty;
            this.CreatedByUser = new clsUser();
        }
        
        public bool AddNewTest()
        {
            this.TestID = clsTestsData.InsertTestIntoDB(this.TestAppointment.TestAppointmentID, 
                                                 (int)this.TestResult, this.Notes, this.CreatedByUser.UserID);

            this.TestAppointment.UpdateTestAppointment(); // to Lock the appointment

            return (this.TestID != -1);
        }

        public static bool IsAtLeastOneTest()
        {
            return false;
        }

        public static clsTest FindTestByTestAppID(int TestAppointmentID)
        {
            int TestID = -1, CreatedByUserID = -1;
            int TestResult = 0; //False
            string Notes = string.Empty;

            if (clsTestsData.GetTestByTestAppointmentID(TestAppointmentID, ref TestID, ref TestResult,
                                            ref Notes, ref CreatedByUserID))
            {
                clsTest test = new clsTest();

                test.TestID = TestID;
                clsTestAppointment testAppointment = clsTestAppointment.FindTestAppointmentByID(TestAppointmentID);
                test.TestAppointment = testAppointment;
                test.TestResult = (clsTest.enTestResult)TestResult; 
                test.Notes = Notes;
                clsUser createdByUser = clsUser.FindUserByID(CreatedByUserID);
                test.CreatedByUser = createdByUser;

                return test;
            }

            return new clsTest();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.eTake:
                    if (this.AddNewTest())
                    {
                        _Mode = enMode.eEdit;
                        return true;
                    }
                    return false;
                case enMode.eEdit:
                    return false;
                default:
                    return false;
            }
        }
    }
}
