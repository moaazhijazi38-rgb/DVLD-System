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
    public partial class frmShowPersonInfo : Form
    {
        private int _ID;
        public frmShowPersonInfo(int ID)
        {
            InitializeComponent();
            _ID = ID;
            ctrlPersonCard1.LoadPersonInfo(_ID);
        }

        private void buClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonCard1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
