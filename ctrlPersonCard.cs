using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;


namespace WindowsFormsApp4
{
    public partial class ctrlPersonCard : UserControl
    {
        clsPersonDataBusiness _Person;
        private int _PersonID;
        public ctrlPersonCard()
        {
            InitializeComponent();
           
        }
        public void LoadID(int ID)
        {
            _PersonID = ID;
        }
        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            if (_PersonID == -1)
            {
                _Person = new clsPersonDataBusiness();
                return;
            }

            _Person = clsPersonDataBusiness.GetPersonInfo(_PersonID);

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
            laCountry.Text = _Person.CountryInfo._CountryName.ToString();

            pbImagePerson.ImageLocation = null;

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
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPerson_Form frm = new AddEditPerson_Form(_PersonID);
            frm.ShowDialog();
        }
        private void laCountry_Click(object sender, EventArgs e)
        {

        }
    }
}
