using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class ShowPersonInfo_Form : Form
    {
        
        public ShowPersonInfo_Form(int ID)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadID(ID);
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
