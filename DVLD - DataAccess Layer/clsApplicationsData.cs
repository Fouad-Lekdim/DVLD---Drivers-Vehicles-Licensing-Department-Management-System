using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD___DataAccess_Layer
{
    public class clsApplicationsData
    {
        private static SqlConnection _connection = new SqlConnection(clsDataAccessSettings.connectionString);
        
        public static int InsertApplicationToDB(int ApplicationTypeID, int personID, DateTime appDate,
                        int ApplicationStatus, decimal paidFees, DateTime lastStatDate, 
                        int createdByID)
        {
            int id = -1;

            string query = @"INSERT INTO Applications
                             (PersonID, ApplicationTypeID, ApplicationDate, ApplicationStatus,
                             LastStatusDate, PaidFees, CreatedByUserID)
                             Values (@personID, @ApplicationTypeID, @AppDate, @ApplicationStatus,
                             @lastStatusDate, @paidFees, @createdByID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, _connection);

            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@personID", personID);
            cmd.Parameters.AddWithValue("@AppDate", appDate);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@lastStatusDate", lastStatDate);
            cmd.Parameters.AddWithValue("@paidFees", paidFees);
            cmd.Parameters.AddWithValue("@createdByID", createdByID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    id = insertedID;
                }
            }
            catch (Exception)
            {

                ;
            }
            finally { _connection.Close(); }

            return id;
        }

        public static int InsertLDLApplicationToDB(int LicenseClassID, int ApplicationID)
        {
            int LdlAppID = -1;

            string query = @"INSERT INTO LocalDrivingLicenseApplications
                             (LicenseClassID, ApplicationID)
                             Values (@LicenseClassID, @ApplicationID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, _connection);

            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LdlAppID = insertedID;
                }
            }
            catch (Exception)
            {

                ;
            }
            finally { _connection.Close(); }

            return LdlAppID;
        }

        public static int GetPassedTests(int ldlApplicationID)
        {
            int passedTests = -1;

            string query = @"SELECT COUNT(*) as PassedTests FROM Tests T
                             INNER JOIN (
                                     SELECT * FROM TestAppointments
                                     WHERE TestAppointments.LDLApplicationID = @ldlApplicationID
                                 ) R1
                             ON R1.TestAppointmentID = T.TestAppointmentID
                             WHERE T.TestResult = 1;
                            ";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@ldlApplicationID", ldlApplicationID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(),out int numOfPassedTests))
                {
                    passedTests = numOfPassedTests;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return passedTests;
        }

        public static DataTable GetAllLocalApplicationsFromDB()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT LDL.LDLApplicationID, C.ClassName, P.NationalNo,
                           (P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') +
                            ISNULL(P.ThirdName + ' ', '') + P.LastName) AS FullName,
                           A.ApplicationDate,
                           ISNULL(PT.PassedTests, 0) AS PassedTests,
                           CASE A.ApplicationStatus
                                WHEN 0 THEN 'New'
                                WHEN 1 THEN 'Completed'
                                WHEN 2 THEN 'Cancelled'
                                ELSE 'Unknown'
                           END AS ApplicationStatus
                           FROM LocalDrivingLicenseApplications LDL
                           JOIN Applications A ON LDL.ApplicationID = A.ApplicationID
                           JOIN LicenseClasses C ON LDL.LicenseClassID = C.LicenseClassID
                           JOIN People P ON A.PersonID = P.PersonID
                           LEFT JOIN (
                                      SELECT TA.LDLApplicationID, COUNT(*) AS PassedTests
                                      FROM Tests T
                                      INNER JOIN TestAppointments TA ON TA.TestAppointmentID = T.TestAppointmentID
                                      WHERE T.TestResult = 1
                                      GROUP BY TA.LDLApplicationID
                                     ) PT ON PT.LDLApplicationID = LDL.LDLApplicationID;
                            ";

            SqlCommand cmd = new SqlCommand(query, _connection);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return dt;
        }

        public static DataTable GetAllApplicationTypesFromDB()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM ApplicationTypes;";

            SqlCommand cmd = new SqlCommand(query, _connection);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return dt;
        }

        public static bool GetApplicationTypeByID(int id, ref string title, ref decimal fee)
        {
            bool isFound = false;

            string query = @"SELECT ApplicationTypeTitle, ApplicationFee FROM ApplicationTypes
                             WHERE ApplicationTypeID = @id;";

            SqlCommand cmd = new SqlCommand(@query, _connection);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                _connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    title = reader["ApplicationTypeTitle"].ToString();
                    fee = Convert.ToDecimal(reader["ApplicationFee"]);
                }

                reader.Close();
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }

            return isFound;
        }

        public static bool UpdateApplicationTypeInDB(int Id, string title, decimal fee)
        {
            bool isUpdated = false;

            string query = @"Update ApplicationTypes
                             SET ApplicationTypeTitle = @title, ApplicationFee = @fee
                             WHERE ApplicationTypeID = @id;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@fee", fee);
            cmd.Parameters.AddWithValue("@id", Id);

            try
            {
                _connection.Open();

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }


            return isUpdated;
        }

        public static int? GetBlockingApplicationStatus(int personID, int licenseClassID)
        {
            // Status: 1 = New, 2 = Cancelled, 3 = Completed (adapt to your enum values)
            string query = @"SELECT TOP 1 A.ApplicationStatus
                     FROM LocalDrivingLicenseApplications LDL
                     JOIN Applications A ON LDL.ApplicationID = A.ApplicationID
                     WHERE A.PersonID = @PersonID
                       AND LDL.LicenseClassID = @LicenseClassID
                       AND A.ApplicationStatus <> @Cancelled
                     ORDER BY A.ApplicationStatus DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PersonID", personID);
                    cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
                    cmd.Parameters.AddWithValue("@Cancelled", (byte)2);   // use your real Cancelled value

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);   // tinyint comes back as byte
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetBlockingApplicationStatus: " + ex.Message);
            }

            return null;
        }

        /* the following method "ActiveLDLApplicationByPersonIDAndClassID_Exists" to be deprecated in the future!
         * Use "GetBlockingApplicationStatus" instead
         */
        public static bool ActiveLDLApplicationByPersonIDAndClassID_Exists(int PersonID, int LicenseClassID)
        {
            bool exists = false;

            // A.ApplicationStatus != 3 means the ApplicationStatus is NOT "Cancelled"!(It is active)
            string query = @"SELECT Found=1
                             WHERE EXISTS
                             (
                                 SELECT LDL.LDLApplicationID, A.ApplicationTypeID, A.PersonID, LDL.LicenseClassID
                                 FROM LocalDrivingLicenseApplications LDL
                                 JOIN Applications A ON LDL.ApplicationID = A.ApplicationID
                                 WHERE A.PersonID = @PersonID AND LDL.LicenseClassID = @LicenseClassID
                                                      AND A.ApplicationStatus != 3
                             );";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                _connection.Open ();
                object result = cmd.ExecuteScalar();

                if (result!= null)
                {
                    exists = true;
                }

            }
            catch (Exception)
            {

                ;
            }
            finally
            {
                _connection.Close ();
            }

            return exists;
        }

        public static bool GetApplicationByID(int ApplicationID, ref int PersonID,
                ref int ApplicationTypeID, ref DateTime ApplicationDate,
                ref int ApplicationStatus, ref DateTime LastStatusDate,
                ref decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;


            string query = @"SELECT PersonID, ApplicationTypeID, ApplicationDate, ApplicationStatus,
                             LastStatusDate, PaidFees, CreatedByUserID FROM Applications
                             WHERE ApplicationID = @ApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    ApplicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    ApplicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    LastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                }

                reader.Close();
            }
            catch (Exception)
            {

                ;
            }
            finally
            {
                _connection.Close();
            }

            return isFound;
        }

        public static bool GetLocalApplicationByID(int LDLApplicationID, ref int LicenseClassID, 
                                                                               ref int ApplicationID)
        {
            bool isFound = false;

            string query = @"SELECT LicenseClassID, ApplicationID FROM LocalDrivingLicenseApplications
                             WHERE LDLApplicationID = @LDLApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LicenseClassID = (int)reader["LicenseClassID"];
                    ApplicationID = (int)reader["ApplicationID"];

                }
                reader.Close();
            }
            catch (Exception)
            {

                ;
            }
            finally
            {
                _connection.Close();
            }

            return isFound;
        }
        
        public static bool UpdateApplicationPaidFees(int ApplicationID, decimal PaidFees)
        {
            bool isUpdated = false;

            string query = @"UPDATE Applications
                             SET PaidFees = @PaidFees
                             WHERE ApplicationID = @ApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);

            try
            {
                _connection.Open();

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }


            return isUpdated;
        }

        public static bool UpdateLocalApplication(int LDLApplicationID, int LicenseClassID)
        {
            bool isUpdated = false;

            string query = @"UPDATE LocalDrivingLicenseApplications
                             SET LicenseClassID = @LicenseClassID
                             WHERE LDLApplicationID = @LDLApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                _connection.Open();

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }


            return isUpdated;
        }

        public static bool DeleteLocalApplicationFromDB(int LDLApplicationID, int ApplicationID)
        {
            bool isDeleted = false;

            string query = @"Delete from LocalDrivingLicenseApplications
                             WHERE LDLApplicationID = @LDLApplicationID;
                             Delete from Applications
                             WHERE ApplicationID = @ApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);

            try
            {
                _connection.Open();

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isDeleted = true;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }

            return isDeleted;
        }

        public static bool UpdateApplicationStatus(int ApplicationID, int ApplicationStatus, 
                                                                            DateTime LastStatusDate)
        {
            bool isUpdated = false;

            string query = @"UPDATE Applications
                             SET ApplicationStatus = @ApplicationStatus, LastStatusDate = @LastStatusDate
                             WHERE ApplicationID = @ApplicationID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                _connection.Open();

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally
            {
                _connection.Close();
            }


            return isUpdated;
        }

    }


    
}
