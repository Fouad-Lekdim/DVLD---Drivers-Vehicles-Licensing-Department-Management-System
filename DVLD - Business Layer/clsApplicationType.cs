using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DVLD___DataAccess_Layer;

namespace DVLD___Business_Layer
{
    public class clsApplicationType
    {
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle  { get; set; }
        public decimal ApplicationFee { get; set; }

        public clsApplicationType()
        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = string.Empty;
            this.ApplicationFee = -1;
        }

        public enum enApplicationType { eNewInterDL = 1, eNewLDL = 2, eReleaseDL = 3,
                                        eRenew = 4, eLost = 5, eDamaged = 9, eRetakeTest = 10 }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationsData.GetAllApplicationTypesFromDB();
        }

        public static clsApplicationType FindApplicationTypeByID(int id)
        {
            
            string title = "";
            decimal fee = -1;

            if (clsApplicationsData.GetApplicationTypeByID(id, ref title, ref fee))
            {
                clsApplicationType applicationType = new clsApplicationType();

                applicationType.ApplicationTypeID = id;
                applicationType.ApplicationTypeTitle = title;
                applicationType.ApplicationFee = fee;

                return applicationType;
            }

            return new clsApplicationType();
        }
        public bool UpdateApplicationType()
        {
            return clsApplicationsData.UpdateApplicationTypeInDB(this.ApplicationTypeID, 
                                                                 this.ApplicationTypeTitle,
                                                                 this.ApplicationFee);
        }

        public bool Save()
        {
            return UpdateApplicationType();
        }

    }
}
