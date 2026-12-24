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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp4
{
    public partial class ctrlPeopleList : UserControl
    {
        public ctrlPeopleList()
        {
            InitializeComponent();
        }

        DataTable TablePeople = new DataTable();
        private void UserControl1_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            RefreshPeopleList();
            cbFiltering.SelectedIndex = 0; 
        }
        public void RefreshPeopleList()
        {
            ctrdgPeoples.DataSource = null;
            TablePeople = clsPersonDataBusiness.GetPeopleList();
            ctrdgPeoples.DataSource = TablePeople;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilterValue.Visible = (cbFiltering.Text != "None");
            tbFilterValue.Text = ""; 

            if (tbFilterValue.Visible)
                tbFilterValue.Focus();
        }
        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiltering.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (tbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                TablePeople.DefaultView.RowFilter = "";
                return;
            }

            if (FilterColumn == "PersonID")
                TablePeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, tbFilterValue.Text.Trim());
            else
                TablePeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, tbFilterValue.Text.Trim());
        }
        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiltering.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void cmsEdit_Click(object sender, EventArgs e)
        {
            int ID = (int)ctrdgPeoples.CurrentRow.Cells[0].Value;



            AddEditPerson_Form Frm = new AddEditPerson_Form(ID);

            Frm.ShowDialog();

            RefreshPeopleList();

        }
        private void cmsDelete_Click(object sender, EventArgs e)
        {
            int ID = (int)ctrdgPeoples.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete Person [" + ID + "]?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;

            if (clsPersonDataBusiness.DeletePerson(ID))
            {
                MessageBox.Show("Deleted Successfully. ", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshPeopleList();
            }
            else
                MessageBox.Show("Deleted Failed. ", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
         
            
        }

        private void cmsShow_Click(object sender, EventArgs e)
        {
            int ID = (int)ctrdgPeoples.CurrentRow.Cells[0].Value;

            ShowPersonInfo_Form frm = new ShowPersonInfo_Form(ID);
            frm.ShowDialog();

        }
    }
}
