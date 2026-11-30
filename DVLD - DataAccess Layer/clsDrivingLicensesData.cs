using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD___DataAccess_Layer
{
    public class clsDrivingLicensesData
    {
        // Returns the new LicenseID, or null on failure
        public static int? AddNewLicense(int driverID, int applicationID, int licenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFee,
            bool isActive, int issueReason, int createdByUserID)
        {
            string query = @"INSERT INTO DrivingLicenses
                             (DriverID, LicenseClassID, ApplicationID, IssueDate, ExpirationDate,
                              IsActive, PaidFee, IssueReason, Notes, CreatedByUserID)
                             VALUES
                             (@DriverID, @LicenseClassID, @ApplicationID, @IssueDate, @ExpirationDate,
                              @IsActive, @PaidFee, @IssueReason, @Notes, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                    cmd.Parameters.AddWithValue("@IssueDate", issueDate);
                    cmd.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@PaidFee", paidFee);
                    cmd.Parameters.AddWithValue("@IssueReason", (byte)issueReason);   // tinyint
                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);// column is NOT NULL
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        return id;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("AddNewLicense: " + ex.Message);
            }

            return null;
        }

        public static bool GetLicenseByID(int licenseID, ref int driverID, ref int applicationID,
            ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFee, ref bool isActive, ref int issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT DriverID, LicenseClassID, ApplicationID, IssueDate, ExpirationDate,
                                    IsActive, PaidFee, IssueReason, Notes, CreatedByUserID
                             FROM DrivingLicenses WHERE LicenseID = @LicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseID", licenseID);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            driverID = Convert.ToInt32(reader["DriverID"]);
                            licenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                            applicationID = Convert.ToInt32(reader["ApplicationID"]);
                            issueDate = Convert.ToDateTime(reader["IssueDate"]);
                            expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                            paidFee = Convert.ToDecimal(reader["PaidFee"]);        // smallmoney -> decimal
                            issueReason = Convert.ToInt32(reader["IssueReason"]);  // tinyint comes back as byte
                            notes = reader["Notes"].ToString();
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetLicenseByID: " + ex.Message);
            }

            return isFound;
        }
        public static bool GetLicenseByApplicationID(int applicationID, ref int driverID, ref int licenseID,
            ref int licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFee, ref bool isActive, ref int issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT LicenseID, DriverID, LicenseClassID, IssueDate, ExpirationDate,
                                    IsActive, PaidFee, IssueReason, Notes, CreatedByUserID
                             FROM DrivingLicenses WHERE ApplicationID = @ApplicationID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            driverID = Convert.ToInt32(reader["DriverID"]);
                            licenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                            licenseID = Convert.ToInt32(reader["LicenseID"]);
                            issueDate = Convert.ToDateTime(reader["IssueDate"]);
                            expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                            paidFee = Convert.ToDecimal(reader["PaidFee"]);        // smallmoney -> decimal
                            issueReason = Convert.ToInt32(reader["IssueReason"]);  // tinyint comes back as byte
                            notes = reader["Notes"].ToString();
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetLicenseByApplicationID: " + ex.Message);
            }

            return isFound;
        }

        public static bool UpdateLicense(int licenseID, int driverID, int applicationID,
            int licenseClassID, DateTime issueDate, DateTime expirationDate, string notes,
            decimal paidFee, bool isActive, int issueReason, int createdByUserID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE DrivingLicenses SET
                                DriverID = @DriverID,
                                LicenseClassID = @LicenseClassID,
                                ApplicationID = @ApplicationID,
                                IssueDate = @IssueDate,
                                ExpirationDate = @ExpirationDate,
                                IsActive = @IsActive,
                                PaidFee = @PaidFee,
                                IssueReason = @IssueReason,
                                Notes = @Notes,
                                CreatedByUserID = @CreatedByUserID
                             WHERE LicenseID = @LicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseID", licenseID);
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                    cmd.Parameters.AddWithValue("@IssueDate", issueDate);
                    cmd.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@PaidFee", paidFee);
                    cmd.Parameters.AddWithValue("@IssueReason", (byte)issueReason);
                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("UpdateLicense: " + ex.Message);
            }

            return rowsAffected > 0;
        }

        // All licenses of one driver (for a "driver's licenses history" grid)
        public static DataTable GetLicensesByDriverID(int driverID)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT L.LicenseID, L.ApplicationID, C.ClassName, L.IssueDate,
                                    L.ExpirationDate, L.IsActive
                             FROM DrivingLicenses L
                             JOIN LicenseClasses C ON L.LicenseClassID = C.LicenseClassID
                             WHERE L.DriverID = @DriverID
                             ORDER BY L.IsActive DESC, L.ExpirationDate DESC;";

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
                Debug.WriteLine("GetLicensesByDriverID: " + ex.Message);
            }

            return dt;
        }

        // Used when renewing or replacing: the old license stops being active
        public static bool DeactivateLicense(int licenseID)
        {
            int rowsAffected = 0;
            string query = "UPDATE DrivingLicenses SET IsActive = 0 WHERE LicenseID = @LicenseID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseID", licenseID);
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

        public static DataTable GetLocalLicensesByDriverID(int driverID,
                                            int newLocal, int renew, int lost, int damaged)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT L.LicenseID, L.ApplicationID, C.ClassName,
                        L.IssueDate, L.ExpirationDate, L.IsActive
                 FROM DrivingLicenses L
                 JOIN Applications A ON L.ApplicationID = A.ApplicationID
                 JOIN LicenseClasses C ON L.LicenseClassID = C.LicenseClassID
                 WHERE L.DriverID = @DriverID
                   AND A.ApplicationTypeID IN (@NewLocal, @Renew, @Lost, @Damaged)
                 ORDER BY L.IsActive DESC, L.ExpirationDate DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverID);
                    cmd.Parameters.AddWithValue("@NewLocal", newLocal);
                    cmd.Parameters.AddWithValue("@Renew", renew);
                    cmd.Parameters.AddWithValue("@Lost", lost);
                    cmd.Parameters.AddWithValue("@Damaged", damaged);

                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetLocalLicensesByDriverID: " + ex.Message);
            }

            return dt;
        }
    }
}
