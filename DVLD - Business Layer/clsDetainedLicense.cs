using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD___DataAccess_Layer;

namespace DVLD___Business_Layer
{
    public class clsDetainedLicense
    {
        public enum enDetainResult { eDetained, eAlreadyDetained, eFailed }
        public enum enReleaseResult { eReleased, eNotDetained, eFailed }
        public int? DetainedLicenseID {  get; private set; }
        public clsDrivingLicense License { get; set; }
        public DateTime DetainDate  { get; set; }
        public decimal FineFee { get; set; }
        public clsUser CreatedByUser { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public clsApplication ReleaseDetainedApplication { get; set; }
        public clsUser ReleasedByUser { get; set; }

        public clsDetainedLicense(clsDrivingLicense license, clsUser createdByUser)
        {
            this.License = license;
            this.DetainDate = DateTime.Now;
            int applicationType = (int)clsApplicationType.enApplicationType.eReleaseDL;
            this.FineFee = clsApplicationType.FindApplicationTypeByID(applicationType).ApplicationFee;
            this.CreatedByUser = createdByUser;
            this.IsReleased = false;
            // "DetainedLicenseID" is not given a value cause at this stage the record is not yet created in DB
            // the rest is Nullable we don't expect to have them at first!
        }
        public clsDetainedLicense(clsDrivingLicense license, DateTime detainDate, decimal fineFee, 
            clsUser createdByUser, bool isReleased, DateTime? releaseDate, 
            clsApplication releaseDetainedApplication, clsUser releasedByUser)
        {
            /* "DetainedLicenseID" is not included here because this constructor for an object that is not saved yet
             * "DetainedLicenseID" will be set later after the data in saved in DB.
             */

            License = license;
            DetainDate = detainDate;
            FineFee = fineFee;
            CreatedByUser = createdByUser;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleaseDetainedApplication = releaseDetainedApplication;
            ReleasedByUser = releasedByUser;
        }

        private clsDetainedLicense(int detainedLicenseID, clsDrivingLicense license, DateTime detainDate, decimal fineFee, clsUser createdByUser, bool isReleased, DateTime? releaseDate, clsApplication releaseDetainedApplication, clsUser releasedByUser)
        {
            /* in this private constructor the parameter "detainedLicenseID" is intentionally not Nullable
             * in order to prevent NULL value to be entered by mistake
             * The Private Constructor is intended for loading already existing data (mainly via Find method) 
             */

            DetainedLicenseID = detainedLicenseID;
            License = license;
            DetainDate = detainDate;
            FineFee = fineFee;
            CreatedByUser = createdByUser;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleaseDetainedApplication = releaseDetainedApplication;
            ReleasedByUser = releasedByUser;
        }

        public bool DetainLicense()
        {
            if (clsDetainedLicenseData.IsLicenseDetained(this.License.LicenseID.Value))
                return false;

            this.DetainedLicenseID = clsDetainedLicenseData.AddNewDetainedLicense(this.License.LicenseID.Value,
                                        this.DetainDate, this.FineFee, this.CreatedByUser.UserID);

            return (this.DetainedLicenseID != null);
        }

        public bool ReleaseLicense()
        {
            if (!clsDetainedLicenseData.IsLicenseDetained(this.License.LicenseID.Value))
                return false;

            int applicationType = (int)clsApplicationType.enApplicationType.eReleaseDL;

            this.IsReleased = clsDetainedLicenseData.ReleaseLicenseWithApplication(this.DetainedLicenseID.Value,
                                            this.License.Driver.Person.PersonID,
                                            applicationType,
                                            clsApplicationType.FindApplicationTypeByID(applicationType).ApplicationFee,
                                            this.ReleasedByUser.UserID, // this object is loaded from UI
                                            DateTime.Now,
                                            out int? releaseApplicationID
                                            );

            if (this.IsReleased)
            {
                this.ReleaseDate = DateTime.Now;
                this.ReleaseDetainedApplication = clsApplication.FindApplicationByID(releaseApplicationID.Value);
            }

            return this.IsReleased;
        }

        public static clsDetainedLicense FindActiveDetainByLicenseID(int licenseID)
        {
            int detainID, createdByUserID;
            DateTime detainDate; 
            bool isReleased;
            decimal fineFee;
            DateTime? releaseDate; 
            int? releaseApplicationID, releasedByUserID;

            if (clsDetainedLicenseData.GetActiveDetainByLicenseID(licenseID, out detainID, out detainDate,
                            out fineFee, out createdByUserID, out isReleased, out releaseDate,
                            out releaseApplicationID, out releasedByUserID))
            {
                return new clsDetainedLicense(detainID,
                                              clsDrivingLicense.FindLicenseByID(licenseID),
                                              detainDate,
                                              fineFee,
                                              clsUser.FindUserByID(createdByUserID),
                                              isReleased,
                                              releaseDate,
                                              clsApplication.FindApplicationByID((releaseApplicationID!=null)? releaseApplicationID.Value:-1),
                                              clsUser.FindUserByID((releasedByUserID!=null)? releasedByUserID.Value:-1));
            }

            return null;
        }
    }
}
