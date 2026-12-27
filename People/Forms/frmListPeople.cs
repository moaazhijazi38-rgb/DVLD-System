using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;

namespace WindowsFormsApp4
{
    public partial class frmListPeople : Form
    {
        public frmListPeople()
        {
            InitializeComponent();
        }
        private void _RefreashPeopleList()
        {
            ctrlPeopleList1.RefreshPeopleList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void dgvPeopleList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson Frm = new frmAddEditPerson();
            
            Frm.ShowDialog();

            _RefreashPeopleList();
        }

        private void ctrlPeopleList1_Load(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {

        }
    }
}
