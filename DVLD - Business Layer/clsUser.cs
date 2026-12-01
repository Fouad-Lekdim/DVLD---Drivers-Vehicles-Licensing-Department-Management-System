using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD___Business_Layer
{

    public class clsUser
    {

        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsPerson person { get; set; }

        enum enMode { eAddNew, eEdit };
        enMode _Mode;

        public clsUser()
        {
            UserID = -1;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = false;
            person = new clsPerson();

            this._Mode = enMode.eAddNew;
        }

        public clsUser(int UserID, string UserName, string Password, bool IsActive,  clsPerson person)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.person = person;

            this._Mode = enMode.eEdit;
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsersFromDB();
        }

        public static bool AddNewUser(clsUser user)
        {
            user.UserID = clsUsersData.AddNewUserToDB(user.person.PersonID, user.UserName,
                user.Password, user.IsActive);

            return (user.UserID != -1);
        }

        public static clsUser FindUserByID(int UserID)
        {
            clsUser user = new clsUser();

            string userName = "";
            string password = string.Empty;
            bool isActive = false;
            int personID = -1;

            if (clsUsersData.GetUserByID(UserID, ref userName, ref password, ref isActive, ref personID))
            {
                user.person = clsPerson.FindPersonByID(personID);
                user.UserID = UserID;
                user.UserName = userName;
                user.Password = password;
                user.IsActive = isActive;
                
                user._Mode = enMode.eEdit;
            }

            return user;
        }

        public static clsUser FindUserByPersonID(int personID)
        {
            clsUser user = new clsUser();
            string username = string.Empty;
            string password = string.Empty;
            bool isActive = false;
            int userID = -1;

            if (clsUsersData.GetUserByPersonID(personID, ref username, ref password, ref isActive, ref userID))
            {
                user.person = clsPerson.FindPersonByID(personID);
                user.UserID = userID;
                user.UserName = username;
                user.Password = password;
                user.IsActive = isActive;

                user._Mode = enMode.eEdit;
            }
            
            return user;
        }

        public static clsUser FindUserByUsername(string username)
        {
            clsUser user = new clsUser();
            int personID = -1;
            string password = string.Empty;
            bool isActive = false;
            int userID = -1;

            if(clsUsersData.GetUserByUsername(username, ref userID, ref personID, ref password, ref isActive))
            {
                user.person = clsPerson.FindPersonByID(personID);
                user.UserID = userID;
                user.UserName = username;
                user.Password= password;
                user.IsActive= isActive;

                user._Mode= enMode.eEdit;
            }

            return user;
        }

        public static bool UpdateUser(clsUser user)
        {
            return (clsUsersData.UpdateUser(user.UserID, user.UserName, user.Password, user.IsActive));
        }

        public static bool DeleteUser(clsUser user)
        {
            return clsUsersData.DeleteUserFromDB(user.UserID);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.eAddNew:
                    if (AddNewUser(this))
                    {
                        _Mode = enMode.eEdit;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.eEdit:
                    if (UpdateUser(this))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                default:
                    return false;
            }
        }

    }
}
