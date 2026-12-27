using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsPersonDataAccess
    {
        static string connectionstring = "Server=.;Database=DVLD;Integrated Security=True;";

        static public DataTable Listpeoples()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(connectionstring);
            string query = "SELECT People.PersonID, People.NationalNo, People.FirstName, People.SecondName," +
                            " People.ThirdName, People.LastName, People.DateOfBirth, Gendor=" +
                                " case" +
                                " when People.Gendor = 1 then 'Female'" +
                                " else 'Male'" +
                                " end" +
                            " , People.Address, People.Phone, People.Email, Countries.CountryName FROM People" +
                            " INNER JOIN Countries" +
                            " ON People.NationalityCountryID = Countries.CountryID";

            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Reader.Close();

            }
            catch
            {
                Console.WriteLine("Error: {0}", "Error in getting FirstName");
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }

        static public int AddNewPerson(string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, short Gendor,
            string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;
            SqlConnection Connection = new SqlConnection(connectionstring);

            string query = @"INSERT INTO People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
                     VALUES (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath);
                     SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);

            if (!string.IsNullOrEmpty(ThirdName))
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gendor", Gendor);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);

            if (!string.IsNullOrEmpty(Email))
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", DBNull.Value);

            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (!string.IsNullOrEmpty(ImagePath))
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }
            }
            catch (Exception ex)
            {
                throw;
                return -1;
            }
            finally
            {
                Connection.Close();
            }

            return PersonID;
        }

        static public bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, short Gendor,
            string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            bool isUpdated = false;
            SqlConnection Connection = new SqlConnection(connectionstring);

            string query = @"Update People set 
                    NationalNo = @NationalNo,
                    FirstName = @FirstName,
                    SecondName = @SecondName,
                    ThirdName = @ThirdName,
                    LastName = @LastName,
                    DateOfBirth = @DateOfBirth,
                    Gendor = @Gendor,
                    Address = @Address,
                    Phone = @Phone,
                    Email = @Email,
                    NationalityCountryID = @NationalityCountryID,
                    ImagePath = @ImagePath 
                    Where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);

            if (!string.IsNullOrEmpty(ThirdName))
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gendor", Gendor);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);

            if (!string.IsNullOrEmpty(Email))
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", DBNull.Value);

            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (!string.IsNullOrEmpty(ImagePath))
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                int rowAffected = Command.ExecuteNonQuery();

                if (rowAffected > 0)
                {
                    isUpdated = true;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }
            return isUpdated;
        }

        static public bool Find(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName,
           ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref  short Gendor,
            ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(connectionstring);
            string query = "SELECT * FROM People Where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    isFound = true;

                    NationalNo = (string)Reader["NationalNo"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gendor = Convert.ToInt16(Reader["Gendor"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "";

                }
                else
                    isFound = false;

                Reader.Close();

            }
            catch
            {
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }

        static public bool Find(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
                ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref short Gendor,
               ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(connectionstring);
            string query = "SELECT * FROM People Where NationalNo = @NationalNo";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    isFound = true;

                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gendor = Convert.ToInt16(Reader["Gendor"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "";

                }
                else
                    isFound = false;

                Reader.Close();

            }
            catch
            {
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }


        static public bool DeletePerson(int PersonID)
        {
            bool results = false;
            SqlConnection Connecion = new SqlConnection(connectionstring);

            string query = "DELETE FROM People " +
                "WHERE PersonID in ( " + PersonID + " )";


            SqlCommand Command = new SqlCommand(query, Connecion);

            try
            {
                Connecion.Open();
                int rowAffected = Command.ExecuteNonQuery();

                if (rowAffected > 0)
                {
                    results = true;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connecion.Close();
            }
            return results;
        }

        static public bool isPersonExistByID(int ID)
        {
            bool isFound = false;
            SqlConnection Connecion = new SqlConnection(connectionstring);

            string query = "Select * from People " +
                "WHERE PersonID in ( " + ID + " )";


            SqlCommand Command = new SqlCommand(query, Connecion);

            try
            {
                Connecion.Open();
                int rowAffected = Command.ExecuteNonQuery();

                if (rowAffected > 0)
                {
                    isFound = true;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connecion.Close();
            }
            return isFound;
        } 
        static public bool isPersonExistByNationalNo(string NationalNo)
        {
            bool isFound = false;
            SqlConnection Connecion = new SqlConnection(connectionstring);

            string query = "Select * from People " +
                "WHERE NationalNo in ( " + NationalNo + " )";


            SqlCommand Command = new SqlCommand(query, Connecion);

            try
            {
                Connecion.Open();
                int rowAffected = Command.ExecuteNonQuery();

                if (rowAffected > 0)
                {
                    isFound = true;
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connecion.Close();
            }
            return isFound;
        }

    }
}
