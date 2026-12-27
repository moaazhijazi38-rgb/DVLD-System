using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsCountryDataAccess
    {
        static string connectionstring = "Server=.;Database=DVLD;Integrated Security=True;";
        static public bool GetCountryInfoByID(int CountryID, ref string CountryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(connectionstring);

            string query = "SELECT * FROM Countries where CountryID = @CountryID";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;
                    CountryName = (string)reader["CountryName"];
                }

            }
            catch (Exception ex)
            {
                isFound = false;
            }

            return isFound;
        }
        static public bool GetCountryInfoByCountryName(ref int CountryID, string CountryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(connectionstring);

            string query = "SELECT * FROM Countries where CountryName = @CountryName";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    CountryID = (int)reader["CountryID"];
                }

            }
            catch (Exception ex)
            {
                isFound = false;
            }

            return isFound;
        }
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(connectionstring);

            string query = "SELECT * FROM Countries";
            SqlCommand command = new SqlCommand(query, connection);

         
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
               
                if (reader.HasRows)
                    dt.Load(reader);
               
            }
            catch (Exception ex) 
            {
                return null;
            }
         
            return dt;
        }

    }
}
