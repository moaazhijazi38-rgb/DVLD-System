using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsPersonDataBusiness
    {
        enum eMode { Add, Update };
        eMode Mode = eMode.Update;
        public int _PersonID { get; set; }
        public string _NationalNo { get; set; }
        public string _FirstName{get; set; }
        public string _SecondName{get; set; }
        public string _ThirdName{get; set; }
        public string _LastName{get; set; }
        public DateTime _DateOfBirth {get; set; }
        public int NationalityCountryID { get; set; }
        public short  Gendor { get; set; }
        public string _Email{get; set; }
        public string _Address{get; set; }
        public string _Phone { get; set; }
        public string _ImagePath { get; set; }
        public clsCountryDataBusiness CountryInfo;

        public clsPersonDataBusiness()
        {

            Mode = eMode.Add;
        }
        private clsPersonDataBusiness(int PersonID, string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, short Gendor,
            string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            
            this.CountryInfo = clsCountryDataBusiness.GetCountryInfoByID(NationalityCountryID);

            _PersonID = PersonID;
            _NationalNo = NationalNo;
            _FirstName = FirstName;
            _SecondName = SecondName;
            _ThirdName = ThirdName;
            _LastName = LastName;
            _DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            _Address = Address;
            _Phone = Phone;
            _Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            _ImagePath = ImagePath;

            Mode = eMode.Update;
        }
        private bool _AddNewPerson()
        {
            _PersonID = clsPersonDataAccess.AddNewPerson(
                _NationalNo, _FirstName, _SecondName,
                _ThirdName, _LastName, _DateOfBirth, Gendor,
                _Address, _Phone, _Email, NationalityCountryID, _ImagePath);

            return (_PersonID != -1);
        }
        private bool _EditPerson()
        {
            return clsPersonDataAccess.UpdatePerson(
                _PersonID, _NationalNo, _FirstName,
                _SecondName, _ThirdName, _LastName, 
                _DateOfBirth, Gendor, _Address, _Phone,
                _Email, NationalityCountryID, _ImagePath);
        } 
        public bool savePersone()
        {
            switch(Mode){

                case eMode.Add:
                    
                    if (_AddNewPerson())
                    {
                        Mode = eMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case eMode.Update:
                    return _EditPerson();
            }

            return false;
        }
        static public DataTable GetPeopleList()
        {
            return clsPersonDataAccess.Listpeoples();
        } 
        static public DataTable GetCountry()
        {
            return clsCountryDataBusiness.GetAllCountries();
        }
        static public clsPersonDataBusiness GetPersonInfo(int ID)
        {
            int NationalityCountryID = 0;
            DateTime DateOfBirth = DateTime.MinValue;
            short Gendor = 0;
            string NationalNo = "" , FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";

            if (clsPersonDataAccess.Find(ID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPersonDataBusiness(ID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor
                                       , Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;

        }
        static public clsPersonDataBusiness GetPersonInfo(string NationalNo)
        {
            int NationalityCountryID = 0, PersonID = -1 ;
            DateTime DateOfBirth = DateTime.MinValue;
            short Gendor = 0;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";

            if (clsPersonDataAccess.Find(NationalNo,ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPersonDataBusiness(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor
                                       , Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;

        }
        static public bool DeletePerson(int ID)
        {
            return clsPersonDataAccess.DeletePerson(ID);
        }
        static public bool IsPersonExist(int ID)
        {
            return clsPersonDataAccess.isPersonExistByID(ID);
        }
        static public bool IsPersonExist(string NationalNo)
        {
            return clsPersonDataAccess.isPersonExistByNationalNo(NationalNo);
        }

    }
}
