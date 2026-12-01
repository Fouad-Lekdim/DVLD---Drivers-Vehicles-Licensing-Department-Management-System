using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___Business_Layer
{
    public class clsDriver
    {
        public int? DriverID { get; private set; }
        public clsPerson Person { get; set; }
        public DateTime CreateDate { get; set; }
        public clsUser CreatedByUser { get; set; }

        public clsDriver(clsPerson person, DateTime createDate, clsUser createdByUser)
        {
            Person = person;
            CreateDate = createDate;
            CreatedByUser = createdByUser;

            /* DriverID is not considered here because this constructor is for inserting a new driver in DB
             * So DriverID is Null because not inserted yet
             */
        }

        private clsDriver(int driverID, clsPerson person, DateTime createDate, clsUser createdByUser)
        {
            DriverID = driverID;
            Person = person;
            CreateDate = createDate;
            CreatedByUser = createdByUser;
        }

        public bool AddNewDriver()
        {
            this.DriverID = clsDriversData.AddNewDriver(this.Person.PersonID, this.CreateDate, this.CreatedByUser.UserID);

            return (this.DriverID != null);
        }

        public static clsDriver FindDriverByID(int driverID)
        {
            int personID = -1, CreatedByUserID = -1;
            DateTime CreateDate = default;

            if (clsDriversData.GetDriverByID(driverID, ref personID, ref CreateDate, ref CreatedByUserID))
            {

                return new clsDriver(driverID, clsPerson.FindPersonByID(personID), CreateDate,
                                                    clsUser.FindUserByID(CreatedByUserID));
            }

            return null;
        }

        public static clsDriver FindDriverByPersonID(int personID)
        {
            int driverID = -1, CreatedByUserID = -1;
            DateTime CreateDate = default;

            if (clsDriversData.GetDriverByPersonID(personID, ref driverID, ref CreateDate, ref CreatedByUserID))
            {

                return new clsDriver(driverID, clsPerson.FindPersonByID(personID), CreateDate,
                                                    clsUser.FindUserByID(CreatedByUserID));
            }

            return null;
        }

        public bool Save()
        {
            if (this.AddNewDriver())
                return true;
            else
                return false;
        }
    }
}
