using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DVLD___DataAccess_Layer
{
    public class clsDriversData
    {
        // Returns the new DriverID, or null on failure
        public static int? AddNewDriver(int personID, DateTime createDate, int createdByUserID)
        {
            string query = @"INSERT INTO Drivers (PersonID, CreateDate, CreatedByUserID)
                             VALUES (@PersonID, @CreateDate, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personID);
                    cmd.Parameters.AddWithValue("@CreateDate", createDate);
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        return id;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("AddNewDriver: " + ex.Message);
            }

            return null;
        }

        public static bool GetDriverByID(int driverID, ref int personID,
            ref DateTime createDate, ref int createdByUserID)
        {
            string query = @"SELECT PersonID, CreateDate, CreatedByUserID
                             FROM Drivers WHERE DriverID = @DriverID;";

            return _ReadDriver(query, "@DriverID", driverID, ref personID, ref createDate, ref createdByUserID);
        }

        // A person can be a driver only once, so this returns at most one row
        public static bool GetDriverByPersonID(int personID, ref int driverID,
            ref DateTime createDate, ref int createdByUserID)
        {
            bool isFound = false;
            string query = @"SELECT DriverID, CreateDate, CreatedByUserID
                             FROM Drivers WHERE PersonID = @PersonID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personID);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            driverID = Convert.ToInt32(reader["DriverID"]);
                            createDate = Convert.ToDateTime(reader["CreateDate"]);
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetDriverByPersonID: " + ex.Message);
            }

            return isFound;
        }

        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT D.DriverID, D.PersonID, P.NationalNo,
                                    (P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') +
                                     ISNULL(P.ThirdName + ' ', '') + P.LastName) AS FullName,
                                    D.CreateDate
                             FROM Drivers D
                             JOIN People P ON D.PersonID = P.PersonID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetAllDrivers: " + ex.Message);
            }

            return dt;
        }

        // Shared reader for lookups by DriverID
        private static bool _ReadDriver(string query, string paramName, int paramValue,
            ref int personID, ref DateTime createDate, ref int createdByUserID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue(paramName, paramValue);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            personID = Convert.ToInt32(reader["PersonID"]);
                            createDate = Convert.ToDateTime(reader["CreateDate"]);
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReadDriver: " + ex.Message);
            }

            return isFound;
        }
    }
}
