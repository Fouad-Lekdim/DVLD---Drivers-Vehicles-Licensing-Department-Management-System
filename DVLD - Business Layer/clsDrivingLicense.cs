using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___Business_Layer
{
    /* Convention for this class: "not set" is represented by null
     * (LicenseID, Driver, Application, LicenseClass, CreatedByUser),
     * not by -1 or empty placeholder objects. */
    public class clsDrivingLicense
    {
        public enum enMode { eAddNew, eEdit }

        public enum enIssueReason
        {
            eFirstTime = 1,
            eRenew = 2,
            eReplacementDamaged = 3,
            eReplacementLost = 4
        }

        /*
         * IssueReasonText property conserns the Screen in UI layer and shouldn't exist in the Business Layer
         * because the BLL must never know about the UI layer 
         * the UI Layer depends on the BLL and NOT the opposite.
         * But for LEARNING PURPOSES it's fine to have this property.
         */
        public string IssueReasonText
        {
            get
            {
                switch (IssueReason)
                {
                    case enIssueReason.eFirstTime: return "First Time";
                    case enIssueReason.eRenew: return "Renew";
                    case enIssueReason.eReplacementDamaged: return "Replacement for Damaged";
                    case enIssueReason.eReplacementLost: return "Replacement for Lost";
                    default: return "UNKNOWN";
                }
            }
        }

        // Properties
        public int? LicenseID { get; private set; }
        public clsDriver Driver { get; set; }
        public clsLicenseClasse LicenseClass { get; set; }
        public clsApplication Application { get; set; }
        public DateTime IssueDate { get; private set; }
        public DateTime ExpirationDate { get; private set; }
        public bool IsActive { get; set; }
        public decimal PaidFee { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string Notes { get; set; }          // null = no notes
        public clsUser CreatedByUser { get; set; }

        public bool IsDetained => clsDetainedLicenseData.IsLicenseDetained(this.LicenseID.Value);

        // Derived state: read-only, always consistent with LicenseID
        public enMode Mode => LicenseID == null ? enMode.eAddNew : enMode.eEdit;
        public bool IsNew => LicenseID == null;
        public bool IsExpired => ExpirationDate < DateTime.Today;



        // Public constructor: create a NEW license (not saved yet)
        public clsDrivingLicense(clsDriver driver, clsApplication application,
            clsLicenseClasse licenseClass, enIssueReason issueReason,
            string notes, clsUser createdByUser)
        {
            if (driver == null) throw new ArgumentNullException(nameof(driver));
            if (application == null) throw new ArgumentNullException(nameof(application));
            if (licenseClass == null) throw new ArgumentNullException(nameof(licenseClass));
            if (createdByUser == null) throw new ArgumentNullException(nameof(createdByUser));

            Driver = driver;
            Application = application;
            LicenseClass = licenseClass;
            IssueReason = issueReason;
            Notes = notes;
            CreatedByUser = createdByUser;

            IssueDate = DateTime.Now;
            ExpirationDate = IssueDate.AddYears(licenseClass.ValidityLength);
            PaidFee = licenseClass.ClassFee;
            IsActive = true;
            // LicenseID stays null: not saved yet
        }

        // Private constructor: rebuild an EXISTING license (used by Find...)
        private clsDrivingLicense(int licenseID, clsDriver driver, clsApplication application,
            clsLicenseClasse licenseClass, DateTime issueDate, DateTime expirationDate,
            bool isActive, decimal paidFee, enIssueReason issueReason,
            string notes, clsUser createdByUser)
        {
            LicenseID = licenseID;
            Driver = driver;
            Application = application;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            PaidFee = paidFee;
            IssueReason = issueReason;
            Notes = notes;
            CreatedByUser = createdByUser;
        }

        // Find: returns null when the license does not exist
        public static clsDrivingLicense FindLicenseByID(int licenseID)
        {
            int driverID = -1, applicationID = -1, licenseClassID = -1, createdByUserID = -1;
            int issueReason = 0;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            bool isActive = false;
            decimal paidFee = 0;
            string notes = null;

            if (!clsDrivingLicensesData.GetLicenseByID(licenseID, ref driverID, ref applicationID,
                    ref licenseClassID, ref issueDate, ref expirationDate, ref notes,
                    ref paidFee, ref isActive, ref issueReason, ref createdByUserID))
            {
                return null;
            }

            return new clsDrivingLicense(
                licenseID,
                clsDriver.FindDriverByID(driverID),
                clsApplication.FindApplicationByID(applicationID),
                clsLicenseClasse.FindClassByID(licenseClassID),
                issueDate,
                expirationDate,
                isActive,
                paidFee,
                (enIssueReason)issueReason,
                notes,
                clsUser.FindUserByID(createdByUserID));
        }

        public static clsDrivingLicense FindLicenseByApplicationID(int applicationID)
        {
            int driverID = -1, licenseID = -1, licenseClassID = -1, createdByUserID = -1;
            int issueReason = 0;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            bool isActive = false;
            decimal paidFee = 0;
            string notes = null;

            if (!clsDrivingLicensesData.GetLicenseByApplicationID(applicationID, ref driverID, ref licenseID,
                    ref licenseClassID, ref issueDate, ref expirationDate, ref notes,
                    ref paidFee, ref isActive, ref issueReason, ref createdByUserID))
            {
                return null;
            }

            return new clsDrivingLicense(
                licenseID,
                clsDriver.FindDriverByID(driverID),
                clsApplication.FindApplicationByID(applicationID),
                clsLicenseClasse.FindClassByID(licenseClassID),
                issueDate,
                expirationDate,
                isActive,
                paidFee,
                (enIssueReason)issueReason,
                notes,
                clsUser.FindUserByID(createdByUserID));
        }

        public bool AddNewDrivingLicense()
        {
            this.LicenseID = clsDrivingLicensesData.AddNewLicense(
                             this.Driver.DriverID.Value, Application.ApplicationID, LicenseClass.LicenseClassID,
                             IssueDate, ExpirationDate, Notes, PaidFee, IsActive,
                             (int)IssueReason, CreatedByUser.UserID);

            return LicenseID != null;   // after success, Mode becomes eEdit automatically
        }

        public bool UpdateDrivingLicense()
        {
            // Note: It is necessary to add .Value for Driver.DriverID because it is declared of type int? in clsDriver
            //       and we should never allow to be null in UpdateLicense because it is a Not NULL column in
            //       DrivingLicenses table in DB (and logically we can't have a License with missing driver!).
            //       So ".Value" throws an exception if the DriverID does NOT Have Value (Null).
            //       the exception helps us identify the problem quickly by avoiding debugging.

            return clsDrivingLicensesData.UpdateLicense(
                                            LicenseID.Value, Driver.DriverID.Value, Application.ApplicationID,
                                            LicenseClass.LicenseClassID, IssueDate, ExpirationDate, Notes,
                                            PaidFee, IsActive, (int)IssueReason, CreatedByUser.UserID);
        }

        public static DataTable GetLocalLicensesByDriverID(int driverID)
        {
            return clsDrivingLicensesData.GetLocalLicensesByDriverID(
                driverID,
                (int)clsApplicationType.enApplicationType.eNewLDL,
                (int)clsApplicationType.enApplicationType.eRenew,
                (int)clsApplicationType.enApplicationType.eLost,
                (int)clsApplicationType.enApplicationType.eDamaged);
        }

        // Save: insert or update depending on the derived Mode
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.eAddNew:
                    return this.AddNewDrivingLicense();

                case enMode.eEdit:
                    return this.UpdateDrivingLicense();

                default:
                    return false;
            }
        }

    }
}
