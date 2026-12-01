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
    public class clsApplication
    {

        public int ApplicationID { get; set; }
        public int ApplicationTypeID { get; set; }
        public int PersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        public enMode Mode
        {
            get
            {
                return _Mode;
            }
        }

        public enum enMode { eAddNew, eEdit };
        private enMode _Mode;

        public enum enAppStatus { eNew , eCompleted, eCancelled };

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicationTypeID = -1;
            this.PersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationStatus = (int)enAppStatus.eNew;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;

            this._Mode = enMode.eAddNew;
        }

        public clsApplication(int applicationID, int applicationTypeID, int personID, DateTime applicationDate, 
                                int applicationStatus, DateTime lastStatusDate, decimal paidFees, 
                                int createdByUserID)
        {
            ApplicationID = applicationID;
            ApplicationTypeID = applicationTypeID;
            PersonID = personID;
            ApplicationDate = applicationDate;
            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;

            _Mode = enMode.eEdit;
        }

        public string ConvertApplicationStatusToString()
        {
            switch ((enAppStatus)this.ApplicationStatus)
            {
                case enAppStatus.eNew:
                    return "New";
                case enAppStatus.eCompleted:
                    return "Completed";
                case enAppStatus.eCancelled:
                    return "Cancelled";
                default:
                    return "Unkown";
            }
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.eAddNew:
                    if (this.AddNewApplication())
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

        public static DataTable GetAllLocalApplications()
        {
            return clsApplicationsData.GetAllLocalApplicationsFromDB();
        }

        public bool AddNewApplication()
        {
            this.ApplicationID = clsApplicationsData.InsertApplicationToDB(this.ApplicationTypeID, this.PersonID,
                this.ApplicationDate, this.ApplicationStatus, this.PaidFees,
                this.LastStatusDate, this.CreatedByUserID);

            return this.ApplicationID != -1;
        }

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

        //        localApp.ID = appID;
        //        localApp.DrivingClassID = classID;
        //        localApp.PersonID = personID;
        //        localApp.ApplicationDate = appDate;
        //        localApp.PassedTests = passedTests;
        //        localApp.StatusID = statusID;
        //        localApp.LastStatusDate = lastStatusDate;
        //        localApp.PaidFees = paidFee;
        //        localApp.CreatedByUserID = createdByID;

        //        localApp._Mode = enMode.eEdit;

        //        return localApp;
        //    }

        //    return new clsLocalDLApplication();
        //}

        public static clsApplication FindApplicationByID(int ApplicationID)
        {
            int PersonID = -1, ApplicationTypeID = -1, ApplicationStatus = -1, createdByID = -1;
            decimal PaidFees = -1;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;

            if (clsApplicationsData.GetApplicationByID(ApplicationID, ref PersonID, ref ApplicationTypeID,
                    ref ApplicationDate, ref ApplicationStatus, ref LastStatusDate, ref PaidFees,
                    ref createdByID))
            {
                clsApplication application = new clsApplication();

                application.ApplicationID = ApplicationID;
                application.ApplicationTypeID = ApplicationTypeID;
                application.PersonID = PersonID;
                application.ApplicationDate = ApplicationDate;
                application.ApplicationStatus = ApplicationStatus;
                application.LastStatusDate = LastStatusDate;
                application.PaidFees = PaidFees;
                application.CreatedByUserID = createdByID;
                
                application._Mode = enMode.eEdit;

                return application;
            }

            return new clsApplication();
        }

        public bool UpdateApplication()
        {
            return (clsApplicationsData.UpdateApplicationPaidFees(this.ApplicationID, this.PaidFees)
                    && clsApplicationsData.UpdateApplicationStatus(this.ApplicationID, this.ApplicationStatus,
                                                                   DateTime.Now));
        }

    }

}
