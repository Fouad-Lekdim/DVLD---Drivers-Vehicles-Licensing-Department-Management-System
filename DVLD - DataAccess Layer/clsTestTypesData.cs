using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DVLD___DataAccess_Layer
{
    public class clsTestTypesData
    {
        private static SqlConnection _connection = new SqlConnection(clsDataAccessSettings.connectionString);

        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();


            string query = "SELECT * FROM TestTypes;";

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

        public static bool FindTestTypeByID(int ID, ref string title, ref string description, ref decimal fee)
        {
            bool isFound = false;

            string query = @"SELECT TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFee
                             FROM TestTypes
                             WHERE TestTypeID = @id;";

            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@id", ID);

            try
            {
                _connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    title = reader["TestTypeTitle"].ToString();
                    description = reader["TestTypeDescription"].ToString();
                    fee = Convert.ToDecimal(reader["TestTypeFee"]);
                }
                reader.Close ();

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

        public static bool UpdateTestType(int id, string title, string desciption, decimal fee)
        {
            bool isUpdated = false;
            int affectedRows = 0;

            string query = @"Update TestTypes
                            Set TestTypeTitle = @title, TestTypeDescription = @description,
                                TestTypeFee = @fee
                            WHERE TestTypeID = @id;";

            SqlCommand cmd = new SqlCommand (query, _connection);

            cmd.Parameters.AddWithValue ("@id", id);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@description", desciption);
            cmd.Parameters.AddWithValue("@fee", fee);

            try
            {
                _connection.Open();
                affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    isUpdated = true;

                }

            }
            catch (Exception)
            {

                ;
            }
            finally { _connection.Close(); }

            return isUpdated;

        }
    }
}
