using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace DVLD___DataAccess_Layer
{
    public class clsLicenseClassesData
    {
        static SqlConnection _connection = new SqlConnection(clsDataAccessSettings.connectionString);

        public static List<String> GetAllLicenseClassesNames()
        {
            List<String> LicenseClassesNames = new List<String>();

            string query = @"SELECT ClassName From LicenseClasses;";

            SqlCommand cmd = new SqlCommand(query, _connection);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    LicenseClassesNames.Add(reader.GetValue(0).ToString());
                }
                reader.Close();
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return LicenseClassesNames;
        }
        public static bool GetLicenseClassByID(int classID, ref string classeName,
    ref string classDescrip, ref int MinimumAllowedAge, ref int ValidityLength,
    ref decimal paidFee)
        {
            bool isFound = false;

            string query = @"SELECT ClassName, ClassDescription, MinimumAllowedAge,
                             MinimumAllowedAge, ValidityLength, ClassFee From LicenseClasses
                             WHERE LicenseClassID = @classID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@classID", classID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    classeName = reader["ClassName"].ToString();
                    classDescrip = reader["ClassDescription"].ToString();
                    MinimumAllowedAge = (int)reader["MinimumAllowedAge"];
                    ValidityLength = (int)reader["ValidityLength"];
                    paidFee = Convert.ToDecimal(reader["ClassFee"]);
                }
                reader.Close();
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return isFound;
        }
        public static bool GetLicenseClassByName(string classeName, ref int classID, 
            ref string classDescrip, ref int MinimumAllowedAge, ref int ValidityLength, 
            ref decimal paidFee)
        {
            bool isFound = false;

            string query = @"SELECT LicenseClassID, ClassDescription, MinimumAllowedAge,
                             MinimumAllowedAge, ValidityLength, ClassFee From LicenseClasses
                             WHERE ClassName = @Name;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@Name", classeName);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    classID = (int)reader["LicenseClassID"];
                    classDescrip = reader["ClassDescription"].ToString();
                    MinimumAllowedAge = (int)reader["MinimumAllowedAge"];
                    ValidityLength = (int)reader["ValidityLength"];
                    paidFee = Convert.ToDecimal(reader["ClassFee"]);
                }
                reader.Close ();
            }
            catch (Exception)
            {
                ;
            }       
            finally { _connection.Close(); }

            return isFound;
        }

    }
}
