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
    public class clsDetainedLicenseData
    {
        // Detain: returns the new DetainedLicenseID, or null on failure.
        // IsReleased starts at 0 and the release columns stay NULL.
        public static int? AddNewDetainedLicense(int licenseID, DateTime detainDate,
            decimal fineFee, int createdByUserID)
        {
            string query = @"INSERT INTO DetainedLicenses
                             (DrivingLicenseID, DetainDate, FineFee, CreatedByUserID, IsReleased)
                             VALUES
                             (@LicenseID, @DetainDate, @FineFee, @CreatedByUserID, 0);
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseID", licenseID);
                    cmd.Parameters.AddWithValue("@DetainDate", detainDate);
                    cmd.Parameters.AddWithValue("@FineFee", fineFee);
                    cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        return id;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("AddNewDetainedLicense: " + ex.Message);
            }

            return null;
        }

        // This method insures that no License license is released without an application
        // And no application is done without a release i.e. no orphan row in DB
        public static bool ReleaseLicenseWithApplication(int detainID, int personID,
            int applicationTypeID, decimal applicationFee, int createdByUserID,
            DateTime releaseDate, out int? releaseApplicationID)
        {
            releaseApplicationID = null;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
            {
                connection.Open();
                using (SqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. new application (adapt columns to your Applications table)
                        int newAppID;
                        using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO Applications
                                    (PersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus,
                                     LastStatusDate, PaidFees, CreatedByUserID)
                                VALUES
                                    (@PersonID, @Date, @TypeID, @Completed, @Date, @Fee, @UserID);
                                SELECT SCOPE_IDENTITY();", connection, tx))
                        {
                            cmd.Parameters.AddWithValue("@PersonID", personID);
                            cmd.Parameters.AddWithValue("@Date", releaseDate);
                            cmd.Parameters.AddWithValue("@TypeID", applicationTypeID);
                            cmd.Parameters.AddWithValue("@Completed", (byte)3);
                            cmd.Parameters.AddWithValue("@Fee", applicationFee);
                            cmd.Parameters.AddWithValue("@UserID", createdByUserID);
                            newAppID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. release the detain record, only if it is still detained
                        int rows;
                        using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE DetainedLicenses SET
                                    IsReleased = 1, ReleaseDate = @Date,
                                    ReleasedByUserID = @UserID, ReleaseDetainedApplicationID = @AppID
                                WHERE DetainID = @DetainID AND IsReleased = 0;", connection, tx))
                        {
                            cmd.Parameters.AddWithValue("@Date", releaseDate);
                            cmd.Parameters.AddWithValue("@UserID", createdByUserID);
                            cmd.Parameters.AddWithValue("@AppID", newAppID);
                            cmd.Parameters.AddWithValue("@DetainID", detainID);
                            rows = cmd.ExecuteNonQuery();
                        }

                        if (rows == 0)
                        {
                            tx.Rollback();      // already released: undo the application too
                            return false;
                        }

                        tx.Commit();
                        releaseApplicationID = newAppID;
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("ReleaseLicenseWithApplication: " + ex.Message);
                        tx.Rollback();
                        return false;
                    }
                }
            }
        }


        // Release: only touches the release columns, and only if still detained.
        // I shouldn't use this method because it may leave an orphane row in DB
        // Use ReleaseLicenseWithApplication instead
        public static bool ReleaseLicense(int detainID, DateTime releaseDate,
            int releasedByUserID, int releaseApplicationID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE DetainedLicenses SET
                                IsReleased = 1,
                                ReleaseDate = @ReleaseDate,
                                ReleasedByUserID = @ReleasedByUserID,
                                ReleaseDetainedApplicationID = @ReleaseApplicationID
                             WHERE DetainID = @DetainID AND IsReleased = 0;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DetainID", detainID);
                    cmd.Parameters.AddWithValue("@ReleaseDate", releaseDate);
                    cmd.Parameters.AddWithValue("@ReleasedByUserID", releasedByUserID);
                    cmd.Parameters.AddWithValue("@ReleaseApplicationID", releaseApplicationID);

                    connection.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReleaseLicense: " + ex.Message);
            }

            return rowsAffected > 0;
        }

        public static bool GetDetainedLicenseByID(int detainID,
            out int licenseID, out DateTime detainDate, out decimal fineFee,
            out int createdByUserID, out bool isReleased, out DateTime? releaseDate,
            out int? releaseApplicationID, out int? releasedByUserID)
        {
            string query = @"SELECT DrivingLicenseID, DetainDate, FineFee, CreatedByUserID, IsReleased,
                                    ReleaseDate, ReleaseDetainedApplicationID, ReleasedByUserID
                             FROM DetainedLicenses
                             WHERE DetainID = @DetainID;";

            return _ReadDetainedLicense(query, "@DetainID", detainID, out _,
                out licenseID, out detainDate, out fineFee, out createdByUserID,
                out isReleased, out releaseDate, out releaseApplicationID, out releasedByUserID);
        }

        // The CURRENT detain record of a license (IsReleased = 0), if any.
        // A license can be detained and released many times, so only the active one matters.
        public static bool GetActiveDetainByLicenseID(int licenseID, out int detainID,
            out DateTime detainDate, out decimal fineFee, out int createdByUserID,
            out bool isReleased, out DateTime? releaseDate,
            out int? releaseApplicationID, out int? releasedByUserID)
        {
            string query = @"SELECT TOP 1 DetainID, DetainDate, FineFee, CreatedByUserID,
                                    IsReleased, ReleaseDate, ReleaseDetainedApplicationID, ReleasedByUserID
                             FROM DetainedLicenses
                             WHERE DrivingLicenseID = @LicenseID AND IsReleased = 0
                             ORDER BY DetainID DESC;";

            return _ReadDetainedLicense(query, "@LicenseID", licenseID, out detainID,
                out _, out detainDate, out fineFee, out createdByUserID,
                out isReleased, out releaseDate, out releaseApplicationID, out releasedByUserID,
                licenseIDIsInput: true);
        }

        // Quick check used before detaining (a detained license can't be detained again)
        public static bool IsLicenseDetained(int licenseID)
        {
            string query = @"SELECT Found = 1
                             FROM DetainedLicenses
                             WHERE DrivingLicenseID = @LicenseID AND IsReleased = 0;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseID", licenseID);
                    connection.Open();
                    return cmd.ExecuteScalar() != null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("IsLicenseDetained: " + ex.Message);
            }

            return false;
        }

        // For the "Detained Licenses" list form
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT D.DetainID, D.DrivingLicenseID, D.DetainDate, D.IsReleased,
                                    D.FineFee, D.ReleaseDate, P.NationalNo,
                                    (P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') +
                                     ISNULL(P.ThirdName + ' ', '') + P.LastName) AS FullName,
                                    D.ReleaseDetainedApplicationID
                             FROM DetainedLicenses D
                             JOIN DrivingLicenses L ON D.DrivingLicenseID = L.LicenseID
                             JOIN Drivers DR ON L.DriverID = DR.DriverID
                             JOIN People P ON DR.PersonID = P.PersonID
                             ORDER BY D.IsReleased, D.DetainDate DESC;";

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
                Debug.WriteLine("GetAllDetainedLicenses: " + ex.Message);
            }

            return dt;
        }

        // Shared reader: one query shape, one place for the NULL handling
        private static bool _ReadDetainedLicense(string query, string paramName, int paramValue,
            out int detainID, out int licenseID, out DateTime detainDate, out decimal fineFee,
            out int createdByUserID, out bool isReleased, out DateTime? releaseDate,
            out int? releaseApplicationID, out int? releasedByUserID,
            bool licenseIDIsInput = false)
        {
            // every out parameter must be assigned on every path
            detainID = licenseID = createdByUserID = 0;
            detainDate = DateTime.MinValue;
            fineFee = 0;
            isReleased = false;
            releaseDate = null;
            releaseApplicationID = null;
            releasedByUserID = null;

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

                            if (licenseIDIsInput)
                            {
                                detainID = Convert.ToInt32(reader["DetainID"]);
                                licenseID = paramValue;
                            }
                            else
                            {
                                licenseID = Convert.ToInt32(reader["DrivingLicenseID"]);
                            }

                            detainDate = Convert.ToDateTime(reader["DetainDate"]);
                            fineFee = Convert.ToDecimal(reader["FineFee"]);
                            createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                            isReleased = Convert.ToBoolean(reader["IsReleased"]);

                            releaseDate = reader["ReleaseDate"] == DBNull.Value
                                ? (DateTime?)null : Convert.ToDateTime(reader["ReleaseDate"]);
                            releaseApplicationID = reader["ReleaseDetainedApplicationID"] == DBNull.Value
                                ? (int?)null : Convert.ToInt32(reader["ReleaseDetainedApplicationID"]);
                            releasedByUserID = reader["ReleasedByUserID"] == DBNull.Value
                                ? (int?)null : Convert.ToInt32(reader["ReleasedByUserID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReadDetainedLicense: " + ex.Message);
            }

            return isFound;
        }
    }
}
