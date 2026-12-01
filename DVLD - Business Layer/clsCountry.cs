using DVLD___DataAccess_Layer;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace DVLD___Business_Layer
{
    public class clsCountry
    {
        public int CountryID {  get; set; }
        public string CountryName { get; set; }
        clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = string.Empty;
        }
        public static DataTable GetAllCountries()
        {
            return clsPeopleData.GetAllCountriesFromDB();
        }

        public static clsCountry FindCountryByID(int countryID)
        {
            clsCountry country = new clsCountry();
            string countryName = "";

            if (clsPeopleData.GetCountryByID(countryID, ref countryName))
            {
                country.CountryID = countryID;
                country.CountryName = countryName;
            }

            return country;
        }

        public static clsCountry FindCountryByName(string countryName)
        {
            clsCountry country = new clsCountry();
            int countryID = -1;

            if (clsPeopleData.GetCountryByName(countryName, ref countryID))
            {
                country.CountryID = countryID;
                country.CountryName = countryName;
            }

            return country;
        }

    }
}
