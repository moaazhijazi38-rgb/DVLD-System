using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp4.Properties;


namespace WindowsFormsApp4
{
    public partial class ctrlPersonCard : UserControl
    {
        private clsPersonDataBusiness _Person;
        private int _PersonID;
        public clsPersonDataBusiness SelectedPersonInfo
        {
            get { return _Person; }
        }
        public ctrlPersonCard()
        {
            InitializeComponent();
           
        } 
        private void _FillPersonImage()
        {
            if (_Person.Gendor == 0)
                pbImagePerson.Image = Properties.Resources.Male;
            else
                pbImagePerson.Image = Properties.Resources.add_friend__2_;

            if (!string.IsNullOrEmpty(_Person._ImagePath))
            {
                if (File.Exists(_Person._ImagePath))
                    pbImagePerson.ImageLocation = _Person._ImagePath;
                else
                    MessageBox.Show("Could not find this image: " + _Person._ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _FillPersonInfo()
        {
            _PersonID = _Person._PersonID;
            laPersonID.Text = _Person._PersonID.ToString();
            laName.Text = _Person._FirstName + " " + _Person._SecondName + " " + _Person._ThirdName + " " + _Person._LastName;
            laDateOfBirth.Text = _Person._DateOfBirth.ToString();

            if (_Person.Gendor == 0)
                laGendor.Text = "Male";
            else
                laGendor.Text = "Female";

            laEmail.Text = _Person._Email;
            laNationalNo.Text = _Person._NationalNo;
            laAddress.Text = _Person._Address;
            laPhone.Text = _Person._Phone;
            laCountry.Text = clsCountryDataBusiness.GetCountryInfoByID(_Person.NationalityCountryID)._CountryName.ToString();

            pbImagePerson.ImageLocation = null;
            linkLabel1.Enabled = true;

            _FillPersonImage();

        }
        public void LoadPersonInfo(int ID)
        {
            _PersonID = ID;

            

            if (_PersonID == -1)
            {
                ResetPersonInfo();
                return;
            }

            _Person = clsPersonDataBusiness.GetPersonInfo(_PersonID);
            if(_Person == null)
            {
                MessageBox.Show("No Person With PersonID = " + _PersonID.ToString(), "Error", MessageBoxButtons.OK);
                ResetPersonInfo();
                return;
            }
            _FillPersonInfo();

        }
        public void LoadPersonInfo(string NationalNo)
        {
            
            _Person = clsPersonDataBusiness.GetPersonInfo(NationalNo);
            if (_Person == null)
            {
                MessageBox.Show("No Person With NationalNo = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK);
                ResetPersonInfo();
                return;
            }
            _FillPersonInfo();

        }
        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;
            linkLabel1.Enabled = false;
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_Person == null)
                return;

            frmAddEditPerson frm = new frmAddEditPerson(_PersonID);
            frm.ShowDialog();

            LoadPersonInfo(_Person._PersonID);
        }
        private void laCountry_Click(object sender, EventArgs e)
        {

        }
        public void ResetPersonInfo()
        {
            _PersonID = -1;
            _Person = null;
            laPersonID.Text = "[????]";
            laNationalNo.Text = "[????]";
            laName.Text = "[????]";
            laGendor.Text = "[????]";
            laEmail.Text = "[????]";
            laPhone.Text = "[????]";
            laDateOfBirth.Text = "[????]";
            laCountry.Text = "[????]";
            laAddress.Text = "[????]";
            pbImagePerson.Image = Resources.Male; 
            linkLabel1.Enabled = false; 
        }

    }
}
