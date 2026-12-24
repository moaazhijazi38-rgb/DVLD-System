using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace WindowsFormsApp4
{
    public partial class ctrlAddUpdatePerson : UserControl
    {
        public clsPersonDataBusiness _Person;
        public ctrlAddUpdatePerson()
        {
            InitializeComponent();
            _Person = new clsPersonDataBusiness();
        }
        public void LoadPersonInfo(int ID)
        {
            if (ID == -1)
            {
                _Person = new clsPersonDataBusiness();
                return;
            }

            _Person = clsPersonDataBusiness.GetPersonInfo(ID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + ID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                _Person = new clsPersonDataBusiness();
                return;
            }

             laPersonID.Text = ID.ToString();
             tbFirstName.Text = _Person._FirstName;
             tbSecond.Text = _Person._SecondName;
             tbThird.Text = _Person._ThirdName;
             tbLast.Text = _Person._LastName;
             dtpDateOfBirth.Value = _Person._DateOfBirth;
            
             if (_Person.Gendor == 0)
                 rbMale.Checked = true;
             else
                 rbFemale.Checked = true;
            
             tbEmail.Text = _Person._Email;
             tbNationalNo.Text = _Person._NationalNo;
             tbAddress.Text = _Person._Address;
             tbPhone.Text = _Person._Phone;
             cbCountry.SelectedIndex = _Person._NationalityCountryID - 1;

             if (!string.IsNullOrEmpty(_Person._ImagePath))
             {
                 if (File.Exists(_Person._ImagePath))
                     rbPersonImage.ImageLocation = _Person._ImagePath;
                 else
                     MessageBox.Show("Could not find this image: " + _Person._ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }
            
             llRemoveImage.Visible = (_Person._ImagePath != "");

            
        }
        private void ctrlAddUpdatePerson_Load(object sender, EventArgs e)
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            _FillCountriesInComboBox();
        }
        private void buSave_Click(object sender, EventArgs e)
        {
            
            _Person._FirstName   = tbFirstName.Text;
            _Person._SecondName  = tbSecond.Text;
            _Person._ThirdName   = tbThird.Text;
            _Person._LastName    = tbLast.Text;
            _Person._DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gendor       = rbMale.Checked ? (short)0 : (short)1;
            _Person._Email       = tbEmail.Text;
            _Person._NationalNo  = tbNationalNo.Text;
            _Person._NationalityCountryID   = cbCountry.SelectedIndex + 1;
            _Person._Address     = tbAddress.Text;
            _Person._Phone       = tbPhone.Text;

            if (rbPersonImage.ImageLocation != null)
                _Person._ImagePath = rbPersonImage.ImageLocation;
            else
                _Person._ImagePath = "";

            if(_Person.savePersone())
            {
                MessageBox.Show("Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                laPersonID.Text = _Person._PersonID.ToString();
            }
            else
            {
                MessageBox.Show("Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
           
        }
        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if(rbMale.Checked && rbPersonImage.ImageLocation == null)
            {
                rbPersonImage.Image = Properties.Resources.Male;
            }
        }
        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFemale.Checked && rbPersonImage.ImageLocation == null)
            {
                rbPersonImage.Image = Properties.Resources.add_friend__2_;
            }
        }
        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;

                rbPersonImage.Load(selectedFilePath);

                llRemoveImage.Visible = true;
            }
        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            rbPersonImage.ImageLocation = null;

            if (rbMale.Checked)
                rbPersonImage.Image = Properties.Resources.Male;
            else
                rbPersonImage.Image = Properties.Resources.add_friend__2_;

            llRemoveImage.Visible = false;
        }
        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsPersonDataBusiness.GetCountry();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }

            if (cbCountry.Items.Count > 0)
                cbCountry.FindString("Syria");
        }
        private void cbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void buClose_Click(object sender, EventArgs e)
        {
            this.FindForm()?.Close();
        }


    }
}
