using DVLD___DataAccess_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD___Business_Layer
{
    public class clsPerson
    {
        public int NationalNo { get; set; }
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Country { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string ImagePath { get; set; }

        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - BirthDate.Year;
                if (BirthDate.Date > DateTime.Today.AddYears(-age)) age--;
                return age;
            }
        }

        public string FullName
        {
            get
            {
                return this.FirstName + " " 
                       + ((this.SecondName != string.Empty) ? (this.SecondName + " ") : string.Empty)
                       + ((this.ThirdName != string.Empty) ? (this.ThirdName + " ") : string.Empty)
                       + this.LastName;
            }
        }

        public const string DEFAULT_MALE_IMAGE = "DEFAULT_MALE";
        public const string DEFAULT_FEMALE_IMAGE = "DEFAULT_FEMALE";
        public const string DEFAULT_NULL_IMAGE = "NULL";

        public enum enMode
        {
            eAddNew,
            eEdit
        }

        public enMode Mode;

        public enum enSaveResults { eAddedSuccess, eUpdatedSuccess, eSvFailed }

        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.Gender = "";
            this.BirthDate = DateTime.Now.AddYears(-20);
            this.Country = "";
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.ImagePath = "";

            this.Mode = enMode.eAddNew;
        }
        public clsPerson(int id, int nNo, string firstname, string sdname, string trdname,
            string lastname, string gender, DateTime birthdate, string country,
            string phone, string email, string address, string imagePath)
        {
            this.PersonID = id;
            this.NationalNo = nNo;
            this.FirstName = firstname;
            this.SecondName = sdname;
            this.ThirdName = trdname;
            this.LastName = lastname;
            this.Gender = gender;
            this.BirthDate = birthdate;
            this.Country = country;
            this.Address = address;
            this.Phone = phone;
            this.Email = email;
            this.ImagePath = imagePath;

            this.Mode = enMode.eEdit;
        }

        public static clsPerson FindPersonByID(int id)
        {
            clsPerson person = new clsPerson();

            int nationalNo = 0;
            string firstName = "", secondName = "", thirdName = "", lastName = "";
            string gender = "", phone = "", email = "", address = "", imagePath = "";
            int countryId = -1;
            DateTime birthDate = DateTime.MinValue;

            if (clsPeopleData.GetPersonByID(id, ref nationalNo, ref firstName,
                ref secondName, ref thirdName, ref lastName, ref gender,
                ref birthDate, ref countryId, ref phone, ref email,
                ref address, ref imagePath))
            {
                person.PersonID = id;
                person.NationalNo = nationalNo;
                person.FirstName = firstName;
                person.SecondName = secondName;
                person.ThirdName = thirdName;
                person.LastName = lastName;
                person.Gender = gender;
                person.BirthDate = birthDate;
                person.Country = clsCountry.FindCountryByID(countryId).CountryName;
                person.Phone = phone;
                person.Email = email;
                person.Address = address;
                person.ImagePath = imagePath;

                person.Mode = enMode.eEdit;
            }

            return person;
        }

        public static clsPerson FindPersonByNNo(int nationalNo)
        {
            clsPerson person = new clsPerson();

            int id = 0;
            string firstName = "", secondName = "", thirdName = "", lastName = "";
            string gender = "", phone = "", email = "", address = "", imagePath = "";
            int countryId = -1;
            DateTime birthDate = DateTime.MinValue;

            if (clsPeopleData.GetPersonByNationalNumber(ref id, nationalNo, ref firstName,
                ref secondName, ref thirdName, ref lastName, ref gender,
                ref birthDate, ref countryId, ref phone, ref email,
                ref address, ref imagePath))
            {
                person.PersonID = id;
                person.NationalNo = nationalNo;
                person.FirstName = firstName;
                person.SecondName = secondName;
                person.ThirdName = thirdName;
                person.LastName = lastName;
                person.Gender = gender;
                person.BirthDate = birthDate;
                person.Country = clsCountry.FindCountryByID(countryId).CountryName;
                person.Phone = phone;
                person.Email = email;
                person.Address = address;
                person.ImagePath = imagePath;

                person.Mode = enMode.eEdit;
            }

            return person;
        }

        public static clsPerson FindPersonByFirstName(string firstName)
        {
            clsPerson person = new clsPerson();

            int nationalNo = 0;
            int id = 0;
            string secondName = "", thirdName = "", lastName = "";
            string gender = "", phone = "", email = "", address = "", imagePath = "";
            int countryId = -1;
            DateTime birthDate = DateTime.MinValue;

            if (clsPeopleData.GetPersonByFirstName(ref id, ref nationalNo, firstName,
                ref secondName, ref thirdName, ref lastName, ref gender,
                ref birthDate, ref countryId, ref phone, ref email,
                ref address, ref imagePath))
            {
                person.PersonID = id;
                person.NationalNo = nationalNo;
                person.FirstName = firstName;
                person.SecondName = secondName;
                person.ThirdName = thirdName;
                person.LastName = lastName;
                person.Gender = gender;
                person.BirthDate = birthDate;
                person.Country = clsCountry.FindCountryByID(countryId).CountryName;
                person.Phone = phone;
                person.Email = email;
                person.Address = address;
                person.ImagePath = imagePath;

                person.Mode = enMode.eEdit;
            }

            return person;
        }

        public static DataTable GetAllPeople()
        {
            return clsPeopleData.LoadAllPeopleFromDB();
        }

        public static int AddNewPerson(clsPerson person)
        {
            clsCountry country = clsCountry.FindCountryByName(person.Country);

            if (country == null || country.CountryID == -1)
            {
                return -1;
            }

            int CountryID = country.CountryID;

            return clsPeopleData.AddNewPersonToDB(person.NationalNo, person.FirstName, person.SecondName,
                        person.ThirdName, person.LastName, person.Gender, person.BirthDate, person.Address,
                        CountryID, person.Phone, person.Email, person.ImagePath);
        }

        public static bool UpdatedPerson(clsPerson person)
        {
            clsCountry country = clsCountry.FindCountryByName(person.Country);

            if (country == null || country.CountryID == -1)
            {
                return false;
            }

            int CountryID = country.CountryID;

            return clsPeopleData.UpdatePersonInDB(person.PersonID, person.NationalNo, person.FirstName, person.SecondName,
                        person.ThirdName, person.LastName, person.Gender, person.BirthDate, person.Address, CountryID, 
                        person.Phone, person.Email, person.ImagePath);
        }

        public static bool DeletePerson(ref clsPerson person)
        {
            if (clsPeopleData.DeletePersonFromDB(person.PersonID))
            {
                person = new clsPerson();
                return true;
            }

            return false;
        }

        public enSaveResults Save()
        {
            switch (this.Mode)
            {
                case enMode.eAddNew:
                    int personID = clsPerson.AddNewPerson(this);
                    if (personID != -1)
                    {
                        this.PersonID = personID;
                        this.Mode = enMode.eEdit; // Change mode to Edit after successful addition
                        return enSaveResults.eAddedSuccess;
                    }
                    else
                    {
                        this.PersonID = -1;
                        return enSaveResults.eSvFailed;
                    }
                case enMode.eEdit:
                    if (clsPerson.UpdatedPerson(this))
                    {
                        return enSaveResults.eUpdatedSuccess;
                    }
                    else
                    {
                        return enSaveResults.eSvFailed;
                    }
                default:
                    return enSaveResults.eSvFailed;
            }
        }
    }
}
        