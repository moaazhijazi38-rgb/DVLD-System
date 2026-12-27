using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsCountryDataBusiness
    {
        public int _CountryID { get; set; }
        public string _CountryName { get; set; }

        public clsCountryDataBusiness()
        {
            _CountryID = -1;
            _CountryName = "";
        }
        public clsCountryDataBusiness(int CountryID, string CountryName)
        {
            _CountryID = CountryID;
            _CountryName = CountryName;
        }
        static public clsCountryDataBusiness GetCountryInfoByID(int ID)
        {
            string CountryName = "" ;
            if (clsCountryDataAccess.GetCountryInfoByID(ID, ref CountryName))
            {
                return new clsCountryDataBusiness(ID, CountryName);
            }
            else 
                return null;
        }
        static public clsCountryDataBusiness GetCountryInfoByCountryName(string CountryName)
        {
            int ID = -1;

            if (clsCountryDataAccess.GetCountryInfoByCountryName(ref ID, CountryName))
            {
                return new clsCountryDataBusiness(ID, CountryName);
            }
            else
                return null;
        }
        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        }


    }
}
