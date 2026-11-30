using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD___DataAccess_Layer
{
    public class clsTestAppointmentsData
    {
        private static SqlConnection _connection = new SqlConnection(clsDataAccessSettings.connectionString);

        public static DataTable GetAllTestAppointmentsByApplicationFromDB(int LDLApplicationID)
        {
            DataTable table = new DataTable();

            string query = @"SELECT * FROM TestAppointments
                             WHERE LDLApplicationID = @LDLApplicationID";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);

            try
            {
                _connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return table;
        }

        public static DataTable GetAllTestAppointmentsByApplicationAndTestTypeFromDB(int LDLApplicationID, int TestTypeID)
        {
            DataTable table = new DataTable();

            string query = @"SELECT * FROM TestAppointments
                             WHERE LDLApplicationID = @LDLApplicationID
                             AND   TestTypeID = @TestTypeID";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                _connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return table;
        }

        public static bool IsTestAppointmentsTableEmpty(int LDLApplicationID)
        {
            bool isEmpty = true;

            string query = @"SELECT Found=1
                             WHERE EXISTS
                             (
                                 SELECT TOP 1 TestAppointmentID FROM TestAppointments
                                 WHERE LDLApplicationID = @LDLApplicationID
                             );";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    isEmpty = false;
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

            return isEmpty;
        }
        public static int InsertNewTestAppointments(int LDLApplicationID, int TestTypeID, DateTime AppointmentDate,
                        bool IsLocked, decimal PaidFee,
                        int CreatedByUserID, int RetakeTestApplicationID)
        {
            int id = -1;

            string query = @"INSERT INTO TestAppointments
                             (LDLApplicationID, TestTypeID, AppointmentDate, IsLocked,
                             PaidFee, CreatedByUserID, RetakeTestApplicationID)
                             Values (@LDLApplicationID, @TestTypeID, @AppointmentDate, @IsLocked,
                             @PaidFee, @CreatedByUserID, @RetakeTestApplicationID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, _connection);

            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@IsLocked", IsLocked);
            cmd.Parameters.AddWithValue("@PaidFee", PaidFee);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            if (RetakeTestApplicationID != -1)
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            else
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);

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

        public static int GetTestTrials(int LDLApplicationID, int TestTypeID)
        {
            int trials = -1;

            string query = @"SELECT COUNT(*) as Trials FROM TestAppointments
                             WHERE LDLApplicationID = @LDLApplicationID AND TestTypeID = @TestTypeID
                                                                        AND IsLocked = 1;
                            ";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int numOfTrials))
                {
                    trials = numOfTrials;
                }
            }
            catch (Exception)
            {
                ;
            }
            finally { _connection.Close(); }

            return trials;
        }

        public static bool IsActiveTestAppointmentExistByApplication(int LDLApplicationID)
        {
            bool exists = false;

            string query = @"SELECT Found=1
                             WHERE EXISTS
                             (
                                SELECT TestAppointmentID FROM TestAppointments
                                WHERE LDLApplicationID = @LDLApplicationID AND IsLocked = 0
                             );";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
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
                _connection.Close();
            }

            return exists;
        }

        public static bool IsAllowedToRetakeTest(int LDLApplicationID, int TestTypeID)
        {
            bool exists = false;

            string query = @"SELECT Found=1
                             WHERE EXISTS
                             (
                                SELECT TestID FROM Tests T
                                INNER JOIN TestAppointments TA ON T.TestAppointmentID = TA.TestAppointmentID
                                WHERE TA.LDLApplicationID = @LDLApplicationID AND TA.TestTypeID = @TestTypeID
                                                                              AND T.TestResult = 0
                             );";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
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
                _connection.Close();
            }

            return exists;
        }

        public static bool GetTestAppointmentByID(int TestAppointmentID, ref int LDLApplicationID, ref int TestTypeID,
                ref DateTime AppointmentDate, ref bool IsLocked, ref decimal PaidFee, ref int CreatedByUserID,
                ref int RetakeTestApplicationID)
        {
            bool isFound = false;


            string query = @"SELECT LDLApplicationID, TestTypeID, AppointmentDate, IsLocked,
                             PaidFee, CreatedByUserID, RetakeTestApplicationID FROM TestAppointments
                             WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LDLApplicationID = Convert.ToInt32(reader["LDLApplicationID"]);
                    TestTypeID = Convert.ToInt32(reader["TestTypeID"]);
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    RetakeTestApplicationID = reader["RetakeTestApplicationID"] != DBNull.Value
                                                            ? Convert.ToInt32(reader["RetakeTestApplicationID"])
                                                            : -1;   // or null if using int?
                    PaidFee = Convert.ToDecimal(reader["PaidFee"]);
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

        public static bool GetLatestTestAppointmentByAppID(int LDLApplicationID, ref int TestAppointmentID, ref int TestTypeID,
        ref DateTime AppointmentDate, ref bool IsLocked, ref decimal PaidFee, ref int CreatedByUserID,
        ref int RetakeTestApplicationID)
        {
            bool isFound = false;


            string query = @"SELECT TOP 1 TestAppointmentID, TestTypeID, AppointmentDate, IsLocked,
                             PaidFee, CreatedByUserID, RetakeTestApplicationID FROM TestAppointments
                             WHERE LDLApplicationID = @LDLApplicationID
                             ORDER BY TestAppointmentID DESC;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                    TestTypeID = Convert.ToInt32(reader["TestTypeID"]);
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    RetakeTestApplicationID = reader["RetakeTestApplicationID"] != DBNull.Value
                                                            ? Convert.ToInt32(reader["RetakeTestApplicationID"])
                                                            : -1;   // or null if using int?
                    PaidFee = Convert.ToDecimal(reader["PaidFee"]);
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

        public static bool UpdateTestAppointmentDate(int TestAppointmentID, DateTime AppointmentDate, bool IsLocked)
        {
            bool isUpdated = false;

            string query = @"Update TestAppointments
                             SET AppointmentDate = @AppointmentDate, IsLocked = @IsLocked
                             WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            cmd.Parameters.AddWithValue("@IsLocked", IsLocked);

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
