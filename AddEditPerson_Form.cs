using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class AddEditPerson_Form : Form
    {
        private int _ID = -1;
        public AddEditPerson_Form()
        {
            InitializeComponent();
            labelForm.Text = "Add New Person";
        }

        public AddEditPerson_Form(int ID)
        {
            InitializeComponent();
            _ID = ID;
            labelForm.Text = "Edit Person";

        }

        private void ctrlAddUpdatePerson1_Load(object sender, EventArgs e)
        {

        }

        private void AddEditPerson_Form_Load(object sender, EventArgs e)
        {
            ctrlAddUpdatePerson1.LoadPersonInfo(_ID);
        }
    }
}
