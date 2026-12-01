using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLD___DataAccess_Layer;
using System.Runtime.CompilerServices;

namespace DVLD___Business_Layer
{
    public class clsLocalDLApplication
    {

        public enum enApplyCheck { eCanApply, eHasActiveApplication, eAlreadyHasLicense }

        public static enApplyCheck CheckCanApply(int personID, int licenseClassID)
        {
            int? status = clsApplicationsData.GetBlockingApplicationStatus(personID, licenseClassID);

            if (status == null)
                return enApplyCheck.eCanApply;

            return status == (int)clsApplication.enAppStatus.eCompleted
                ? enApplyCheck.eAlreadyHasLicense
                : enApplyCheck.eHasActiveApplication;
        }

        public int LDLApplicationID {  get; set; }
        public int LicenseClassID { get; set; }
        public clsApplication Application {  get; set; }

        public int PassedTests
        {
            get { return this.GetPassedTests(); }
        }
        public enMode Mode 
        { 
            get
            {
                return _Mode;
            } 
        }

        public enum enMode { eAddNew, eEdit};
        private enMode _Mode;
        public clsLocalDLApplication()
        {
            this.LDLApplicationID = -1;
            this.LicenseClassID = -1;
            this.Application = new clsApplication();
            this.Application.ApplicationTypeID = 2; // New Local Driving License Service

            this._Mode = enMode.eAddNew;
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.eAddNew:
                    if (this.AddNewLocalApplication())
                    {
                        _Mode = enMode.eEdit;
                        return true;
                    }
                    return false;
                case enMode.eEdit:
                    if (this.UpdateLocalApplication())
                    {
                        return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public static DataTable GetAllLocalApplications()
        {
            return clsApplicationsData.GetAllLocalApplicationsFromDB();
        }

        public bool AddNewLocalApplication()
        {
            this.Application.AddNewApplication();

            this.LDLApplicationID = clsApplicationsData.InsertLDLApplicationToDB(this.LicenseClassID,
                this.Application.ApplicationID);

            return this.LDLApplicationID != -1;
        }

        //public bool AddNewLocalApplication()
        //{
        //    this.LDLApplicationID = clsApplicationsData.InsertApplicationToDB(this.DrivingClassID, this.PersonID,
        //        this.ApplicationDate, this.PassedTests, this.PaidFees, this.StatusID,
        //        this.LastStatusDate, this.CreatedByUserID);

        //    return this.ID != -1;
        //}

        //public static clsLocalDLApplication FindLocalAppByPersonIdAndClass(int personID, int classID)
        //{
        //    int appID = -1, passedTests = -1, statusID = -1, createdByID = -1;
        //    decimal paidFee = -1;
        //    DateTime appDate = DateTime.Now, lastStatusDate = DateTime.Now;

        //    if (clsApplicationsData.GetApplicationByPersonIdAndClass(personID, classID, ref appID,
        //            ref appDate, ref passedTests, ref statusID, ref lastStatusDate, ref paidFee,
        //            ref createdByID))
        //    {
        //        clsLocalDLApplication localApp = new clsLocalDLApplication();

        //        localApp.LDLApplicationID = appID;
        //        localApp.LicenseClassID = classID;
        //        localApp.ApplicationID = personID;

        //        localApp._Mode = enMode.eEdit;

        //        return localApp;
        //    }

        //    return new clsLocalDLApplication();
        //}

        public static clsLocalDLApplication FindLocalAppByID(int ldlAppID)
        {
            int LicenseClassID = -1, ApplicationID = -1;

            if (clsApplicationsData.GetLocalApplicationByID(ldlAppID, ref LicenseClassID, ref ApplicationID))
            {
                clsLocalDLApplication localApp = new clsLocalDLApplication();

                localApp.LDLApplicationID = ldlAppID;
                localApp.LicenseClassID = LicenseClassID;
                localApp.Application = clsApplication.FindApplicationByID(ApplicationID);

                if (localApp == null) return new clsLocalDLApplication();

                localApp._Mode = enMode.eEdit;

                return localApp;
            }

            return new clsLocalDLApplication();
        }

        public int GetPassedTests()
        {
            return clsApplicationsData.GetPassedTests(this.LDLApplicationID);
        }
        public static bool ExistsActiveLDLAppByPersonIdANDClassId(int PersonID, int ClassID)
        {
            return clsApplicationsData.ActiveLDLApplicationByPersonIDAndClassID_Exists(PersonID, ClassID);
        }

        public bool IsPersonAgeMeetLicenseClass(string LicenseClassName)
        {
            clsPerson person = clsPerson.FindPersonByID(this.Application.PersonID);
            clsLicenseClasse licenseClass = clsLicenseClasse.FindClassByName(LicenseClassName);

            if (person == null || licenseClass == null)
                return false;

            if (person.Age >= licenseClass.MinimumAllowedAge)
            {
                return true;
            }

            return false;
        }

        public bool UpdateLocalApplication()
        {
            if (clsApplicationsData.UpdateLocalApplication(this.LDLApplicationID, this.LicenseClassID))
            {
                if (this.Application.UpdateApplication())
                {
                    return true;
                }
            }

            return false;
        }

        public bool DeleteLocalApplication()
        {
            return clsApplicationsData.DeleteLocalApplicationFromDB(this.LDLApplicationID, this.Application.ApplicationID);
        }

        public bool CancelApplication()
        {
            return clsApplicationsData.UpdateApplicationStatus(this.Application.ApplicationID,
                                (int)clsApplication.enAppStatus.eCancelled, DateTime.Now);
        }
    }
}
