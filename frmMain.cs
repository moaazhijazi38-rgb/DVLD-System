using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp4.People.Forms;

namespace WindowsFormsApp4
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            clsFormStyle.SetTitleBarColor(this, Color.FromArgb(19, 29, 46), Color.White);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();
        }

        private void MainMenue_Load(object sender, EventArgs e)
        {
            tsmiApplications.Image = IconChar.ClipboardList.ToBitmap(IconFont.Auto, 28, Color.White);
            tsmiPeople.Image = IconChar.Users.ToBitmap(IconFont.Auto, 28, Color.White);

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            frmShowPersonInfoWithFilter frm = new frmShowPersonInfoWithFilter();
            frm.ShowDialog();
        }
    }
}
