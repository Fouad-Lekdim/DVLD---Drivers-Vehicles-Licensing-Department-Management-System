using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD___DataAccess_Layer
{
    public class clsTestsData
    {
        private static SqlConnection _connection = new SqlConnection(clsDataAccessSettings.connectionString);

        public static int InsertTestIntoDB(int TestAppointmentID, int TestResult, string Notes, int CreatedByUserID)
        {
            int TestID = -1;

            string query = @"INSERT INTO Tests
                             (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                             Values (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, _connection);

            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            cmd.Parameters.AddWithValue("@TestResult", TestResult);
            cmd.Parameters.AddWithValue("@Notes", Notes);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                _connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TestID = insertedID;
                }
            }
            catch (Exception)
            {

                ;
            }
            finally { _connection.Close(); }

            return TestID;
        }

        public static bool GetTestByTestAppointmentID(int TestAppointmentID, ref int TestID, 
            ref int TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            string query = @"SELECT TestID, TestResult, Notes, CreatedByUserID
                             FROM Tests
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

                    TestID = Convert.ToInt32(reader["TestID"]);
                    TestResult = Convert.ToInt32(reader["TestResult"]);
                    Notes = reader["Notes"] != DBNull.Value
                                                            ? reader["Notes"].ToString()
                                                            : string.Empty;   // or null if using int?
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
    }
}
