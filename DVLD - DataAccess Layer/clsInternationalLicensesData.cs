using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___DataAccess_Layer
{
    public class clsInternationalLicensesData
    {
        // Returns the new InternationalLicenseID, or null on failure
        public static int? AddNewInternationalLicense(int applicationID, int driverID,
            int localLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int createdByUserID)
        {
            string query = @"INSERT INTO InternationalLicenses
                             (ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                              IssueDate, ExpirationDate, IsActive, CreatedByUserID)
                             VALUES
                             (@ApplicationID, @DriverID, @LocalLicenseID,
                              @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    cmd.Parameters.AddWithValue("@LocalLicenseID", localLicenseID);
                    cmd.Parameters.AddWithValue("@IssueDate", issueDate);
                    cmd.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        return id;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("AddNewInternationalLicense: " + ex.Message);
            }

            return null;
        }

        public static DataTable GetInternationalLicensesByDriverID(int driverID)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT InternationalLicenseID, ApplicationID,
                            IssuedUsingLocalLicenseID AS LocalLicenseID,
                            IssueDate, ExpirationDate, IsActive
                     FROM InternationalLicenses
                     WHERE DriverID = @DriverID
                     ORDER BY IsActive DESC, ExpirationDate DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetInternationalLicensesByDriverID: " + ex.Message);
            }

            return dt;
        }

        public static DataTable GetAllInternationalApplications()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT IL.InternationalLicenseID,
                            IL.ApplicationID,
                            IL.DriverID,
                            IL.IssuedUsingLocalLicenseID AS LocalLicenseID,
                            P.NationalNo,
                            (P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') +
                             ISNULL(P.ThirdName + ' ', '') + P.LastName) AS FullName,
                            A.ApplicationDate,
                            IL.IssueDate,
                            IL.ExpirationDate,
                            IL.IsActive
                     FROM InternationalLicenses IL
                     JOIN Applications A ON IL.ApplicationID = A.ApplicationID
                     JOIN People P ON A.PersonID = P.PersonID
                     ORDER BY IL.InternationalLicenseID DESC;";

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
                Debug.WriteLine("GetAllInternationalApplications: " + ex.Message);
            }

            return dt;
        }
        public static bool GetInternationalLicenseByID(int internationalLicenseID,
            out int applicationID, out int driverID, out int localLicenseID,
            out DateTime issueDate, out DateTime expirationDate,
            out bool isActive, out int createdByUserID)
        {
            // Defaults: every out parameter must be assigned on every path
            applicationID = driverID = localLicenseID = createdByUserID = 0;
            issueDate = expirationDate = DateTime.MinValue;
            isActive = false;

            bool isFound = false;

            string query = @"SELECT ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                                    IssueDate, ExpirationDate, IsActive, CreatedByUserID
                             FROM InternationalLicenses
                             WHERE InternationalLicenseID = @InternationalLicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@InternationalLicenseID", internationalLicenseID);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            applicationID = Convert.ToInt32(reader["ApplicationID"]);
                            driverID = Convert.ToInt32(reader["DriverID"]);
                            localLicenseID = Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);
                            issueDate = Convert.ToDateTime(reader["IssueDate"]);
                            expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetInternationalLicenseByID: " + ex.Message);
            }

            return isFound;
        }

        // ID of the driver's active international license, or null if none
        public static int? GetActiveLicenseIDByDriverID(int driverID)
        {
            // ORDER BY picks the latest one if data ever contains several active rows
            string query = @"SELECT TOP 1 InternationalLicenseID
                             FROM InternationalLicenses
                             WHERE DriverID = @DriverID AND IsActive = 1
                             ORDER BY InternationalLicenseID DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    connection.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetActiveLicenseIDByDriverID: " + ex.Message);
            }

            return null;
        }

        // For the International tab of the license history form

        public static bool UpdateInternationalLicense(int internationalLicenseID, int applicationID,
            int driverID, int localLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int createdByUserID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE InternationalLicenses SET
                                ApplicationID = @ApplicationID,
                                DriverID = @DriverID,
                                IssuedUsingLocalLicenseID = @LocalLicenseID,
                                IssueDate = @IssueDate,
                                ExpirationDate = @ExpirationDate,
                                IsActive = @IsActive,
                                CreatedByUserID = @CreatedByUserID
                             WHERE InternationalLicenseID = @InternationalLicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@InternationalLicenseID", internationalLicenseID);
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    cmd.Parameters.AddWithValue("@LocalLicenseID", localLicenseID);
                    cmd.Parameters.AddWithValue("@IssueDate", issueDate);
                    cmd.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("UpdateInternationalLicense: " + ex.Message);
            }

            return rowsAffected > 0;
        }

        // Used when a new international license replaces the previous one
        public static bool DeactivateLicense(int internationalLicenseID)
        {
            int rowsAffected = 0;
            string query = "UPDATE InternationalLicenses SET IsActive = 0 WHERE InternationalLicenseID = @ID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ID", internationalLicenseID);
                    connection.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("DeactivateLicense: " + ex.Message);
            }

            return rowsAffected > 0;
        }
    }
}
