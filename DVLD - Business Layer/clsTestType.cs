using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DVLD___DataAccess_Layer;

namespace DVLD___Business_Layer
{
    public class clsTestType
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Fee { get; set; }

        public clsTestType()
        {
            this.ID = -1;
            this.Title = string.Empty;
            this.Description = string.Empty;
            this.Fee = -1;
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }

        public bool UpdateTestType()
        {
            return clsTestTypesData.UpdateTestType(this.ID, this.Title, this.Description, this.Fee);
        }

        public static clsTestType FindTestTypeByID(int id)
        {
            
            string title = string.Empty;
            string description = string.Empty;
            decimal fee = -1;

            if (clsTestTypesData.FindTestTypeByID(id, ref title, ref description, ref fee))
            {
                clsTestType clsTest = new clsTestType();

                clsTest.Title = title;
                clsTest.Description = description;
                clsTest.Fee = fee;
                clsTest.ID = id;

                return clsTest;
            }

            return new clsTestType();
        }

        public enum enSave { eSuccessSave, eFailureSave };
        private enSave _SaveResults;

        public enSave Save()
        {
            if (this.UpdateTestType())
            {
                return enSave.eSuccessSave;
            }
            else
            {
                return enSave.eFailureSave;
            }
        }

    }
}
