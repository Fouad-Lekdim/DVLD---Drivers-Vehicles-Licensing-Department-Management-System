using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DVLD___DataAccess_Layer;

namespace DVLD___Business_Layer
{
    public class clsLicenseClasse
    {
        public enum enClass 
        { 
            eClass1 = 1,
            eClass2,
            eClass3,
            eClass4,
            eClass5,
            eClass6,
            eClass7
        }
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int ValidityLength { get; set; }
        public decimal ClassFee { get; set; }

        public clsLicenseClasse()
        {
            this.LicenseClassID = -1;
            this.ClassName = string.Empty;
            this.ClassDescription = string.Empty;
            this.MinimumAllowedAge = -1;
            this.ValidityLength = -1;
            this.ClassFee = -1;
        }

        public static List<String> GetAllClassesNames()
        {
            return clsLicenseClassesData.GetAllLicenseClassesNames();
        }
        public static clsLicenseClasse FindClassByID(int classID)
        {
            int minAge = -1, validity = -1;
            string classDescrip = string.Empty, ClassName = string.Empty;
            decimal classFee = -1;

            if (clsLicenseClassesData.GetLicenseClassByID(classID, ref ClassName, ref classDescrip,
                    ref minAge, ref validity, ref classFee))
            {
                clsLicenseClasse licenseClass = new clsLicenseClasse();

                licenseClass.LicenseClassID = classID;
                licenseClass.ClassName = ClassName;
                licenseClass.ClassDescription = classDescrip;
                licenseClass.MinimumAllowedAge = minAge;
                licenseClass.ValidityLength = validity;
                licenseClass.ClassFee = classFee;

                return licenseClass;
            }

            return new clsLicenseClasse();
        }

        public static clsLicenseClasse FindClassByName(string ClassName)
        {
            int classID = -1, minAge = -1, validity = -1;
            string classDescrip = string.Empty;
            decimal classFee = -1;

            if (clsLicenseClassesData.GetLicenseClassByName(ClassName, ref classID, ref classDescrip,
                    ref minAge, ref validity, ref classFee))
            {
                clsLicenseClasse licenseClass = new clsLicenseClasse();
                
                licenseClass.LicenseClassID = classID;
                licenseClass.ClassName = ClassName;
                licenseClass.ClassDescription = classDescrip;
                licenseClass.MinimumAllowedAge  = minAge;
                licenseClass.ValidityLength = validity;
                licenseClass.ClassFee = classFee;

                return licenseClass;
            }

            return new clsLicenseClasse();
        }


    }
}
