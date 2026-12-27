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

namespace WindowsFormsApp4.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public clsPersonDataBusiness SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectedPersonInfo; }
        }
        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }


        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if(e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
                e.Handled = true;
                return;
            }

            if (cbFilterBy.SelectedIndex == 0)
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int PersonID))
                {
                    ctrlPersonCard1.LoadPersonInfo(PersonID);
                }
                else
                    ctrlPersonCard1.ResetPersonInfo();
            }
            else if (cbFilterBy.SelectedIndex == 1)
            {

                ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text.Trim());

            }
        }
    }
}
