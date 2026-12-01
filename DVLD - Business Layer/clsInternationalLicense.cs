using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD___DataAccess_Layer;
using System.Runtime.InteropServices.WindowsRuntime;

namespace DVLD___Business_Layer
{
    public class clsInternationalLicense
    {
        /* Convention for this class (same as clsDrivingLicense):
         * "not set" is represented by null, not by -1 or empty placeholder objects. 
         */
        public enum enMode { eAddNew, eEdit }

        // Business question: may this license be issued?
        public enum enEligibility
        {
            eEligible,
            eLocalLicenseNotActive,
            eLocalLicenseExpired,
            eAlreadyHasInternationalLicense,
            eLocalLicenseDetained,
            eWrongLicenseClass
        }

        // Technical outcome of Save()
        public enum enSaveResults
        {
            eSaved,
            eNotEligible,   // refused by a business rule; call CheckEligibility for the reason
            eFailed         // database or unexpected error
        }

        // Properties
        public int? InternationalLicenseID { get; private set; }
        public clsApplication Application { get; set; }
        public clsDriver Driver { get; set; }
        public clsDrivingLicense LocalLicense { get; set; }   // IssuedUsingLocalLicenseID
        public DateTime IssueDate { get; private set; }
        public DateTime ExpirationDate { get; private set; }
        public bool IsActive { get; set; }
        public clsUser CreatedByUser { get; set; }

        // Derived state
        public enMode Mode => InternationalLicenseID == null ? enMode.eAddNew : enMode.eEdit;
        public bool IsNew => InternationalLicenseID == null;
        public bool IsExpired => ExpirationDate < DateTime.Today;

        // Public constructor: create a NEW international license (not saved yet)
        public clsInternationalLicense(clsDrivingLicense localLicense, clsUser createdByUser)
        {
            if (localLicense == null) throw new ArgumentNullException(nameof(localLicense));
            if (createdByUser == null) throw new ArgumentNullException(nameof(createdByUser));
            if (localLicense.LicenseID == null)
                throw new ArgumentException("The local license must be saved first.", nameof(localLicense));

            LocalLicense = localLicense;
            Driver = localLicense.Driver;          // same driver as the local license
            CreatedByUser = createdByUser;
            Application = _CreateNewApplicationForInternationalLicense();
            IssueDate = DateTime.Now;
            ExpirationDate = LocalLicense.ExpirationDate;
            IsActive = true;
            // InternationalLicenseID stays null: not saved yet
        }

        // Private constructor: rebuild an EXISTING license (used by Find...)
        private clsInternationalLicense(int internationalLicenseID, clsApplication application,
            clsDriver driver, clsDrivingLicense localLicense, DateTime issueDate,
            DateTime expirationDate, bool isActive, clsUser createdByUser)
        {
            InternationalLicenseID = internationalLicenseID;
            Application = application;
            Driver = driver;
            LocalLicense = localLicense;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            CreatedByUser = createdByUser;
        }

        // Find: returns null when the license does not exist
        public static clsInternationalLicense FindInternationalLicenseByID(int internationalLicenseID)
        {
            if (!clsInternationalLicensesData.GetInternationalLicenseByID(internationalLicenseID,
                    out int applicationID, out int driverID, out int localLicenseID,
                    out DateTime issueDate, out DateTime expirationDate,
                    out bool isActive, out int createdByUserID))
            {
                return null;
            }

            return new clsInternationalLicense(
                internationalLicenseID,
                clsApplication.FindApplicationByID(applicationID),
                clsDriver.FindDriverByID(driverID),
                clsDrivingLicense.FindLicenseByID(localLicenseID),
                issueDate,
                expirationDate,
                isActive,
                clsUser.FindUserByID(createdByUserID));
        }

        public static DataTable GetAllInternationalApplications()
        {
            return clsInternationalLicensesData.GetAllInternationalApplications();
        }

        // Returns the active international license of a driver, or null if none
        public static clsInternationalLicense FindActiveByDriverID(int driverID)
        {
            int? id = clsInternationalLicensesData.GetActiveLicenseIDByDriverID(driverID);
            return id == null ? null : FindInternationalLicenseByID(id.Value);
        }

        // For the history grid (International tab)
        public static DataTable GetInternationalLicensesByDriverID(int driverID)
        {
            return clsInternationalLicensesData.GetInternationalLicensesByDriverID(driverID);
        }

        // Business rule: can this local license be used to get an international one?
        public static bool CanIssueFor(clsDrivingLicense localLicense)
        {
            if (localLicense == null || localLicense.LicenseID == null || localLicense.Driver == null)
                return false;

            // the local license must be active, not expired, and of class 3 (ordinary license)
            // adapt the class check to your rules
            if (!localLicense.IsActive || localLicense.IsExpired)
                return false;

            // the driver must not already hold an active international license
            return FindActiveByDriverID(localLicense.Driver.DriverID.Value) == null;
        }

        private clsApplication _CreateNewApplicationForInternationalLicense()
        {
            clsApplication application = new clsApplication();
            application.ApplicationTypeID = (int)clsApplicationType.enApplicationType.eNewInterDL;
            application.PersonID = this.LocalLicense.Driver.Person.PersonID;
            clsApplicationType applicationType = clsApplicationType.FindApplicationTypeByID((int)clsApplicationType.enApplicationType.eNewInterDL);
            application.PaidFees = applicationType.ApplicationFee;

            application.CreatedByUserID = this.CreatedByUser.UserID;

            return application;
        }

        public bool AddNewInternationalLicense()
        {           
            // application.CreatedByUser Should be loaded in clsApplication itself I think
            InternationalLicenseID = clsInternationalLicensesData.AddNewInternationalLicense(
                        Application.ApplicationID, Driver.DriverID.Value, LocalLicense.LicenseID.Value,
                        IssueDate, ExpirationDate, IsActive, CreatedByUser.UserID);

            return (InternationalLicenseID != null);   // Mode becomes eEdit automatically
        }

        public static enEligibility CheckEligibility(clsDrivingLicense localLicense)
        {
            // this is a public method that can get its parameter value from outside so it needs
            // to throw an exception loudly!
            if (localLicense == null) throw new ArgumentNullException(nameof(localLicense));   // boundary

            if (!localLicense.IsActive)
                return enEligibility.eLocalLicenseNotActive;

            if (localLicense.IsExpired)
                return enEligibility.eLocalLicenseExpired;

            if (localLicense.IsDetained)
                return enEligibility.eLocalLicenseDetained;

            if (localLicense.LicenseClass.LicenseClassID != (int)clsLicenseClasse.enClass.eClass3)
                return enEligibility.eWrongLicenseClass;

            // Put the cheap, state-independent checks first and the one that hits the database last
            if (FindActiveByDriverID(localLicense.Driver.DriverID.Value) != null)
                return enEligibility.eAlreadyHasInternationalLicense;


            return enEligibility.eEligible;
        }
        public bool UpdateInternationalLicense()
        {
            return clsInternationalLicensesData.UpdateInternationalLicense(
                            InternationalLicenseID.Value, Application.ApplicationID, Driver.DriverID.Value,
                            LocalLicense.LicenseID.Value, IssueDate, ExpirationDate, IsActive,
                            CreatedByUser.UserID);
        }

        // Save: insert or update depending on the derived Mode
        public enSaveResults Save()
        {
            // no null check: LocalLicense was validated in the constructor
            switch (Mode)
            {
                case enMode.eAddNew:
                    {
                        var eligibility = CheckEligibility(LocalLicense);
                        if (eligibility != enEligibility.eEligible)
                            return enSaveResults.eNotEligible;

                        // HERE: the best approach is to Insert both the application and International License
                        //       using a single query to avoid orphan insertions
                        //       (To update throughout the whole Project)
                        if (!this.Application.Save()) return enSaveResults.eFailed;

                        return (this.AddNewInternationalLicense()) ? enSaveResults.eSaved : enSaveResults.eFailed;
                    }

                case enMode.eEdit:
                    return (this.UpdateInternationalLicense())? enSaveResults.eSaved: enSaveResults.eFailed;

                default:
                    return enSaveResults.eFailed;
            }
        }
    }
}
