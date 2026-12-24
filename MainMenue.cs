using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace WindowsFormsApp4
{
    public partial class MainMenue : Form
    {
        public MainMenue()
        {
            InitializeComponent();
            clsFormStyle.SetTitleBarColor(this, Color.FromArgb(19, 29, 46), Color.White);

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            People frm = new People();
            frm.ShowDialog();
        }

        private void MainMenue_Load(object sender, EventArgs e)
        {
            tsmiApplications.Image = IconChar.ClipboardList.ToBitmap(IconFont.Auto, 28, Color.White);
            tsmiPeople.Image = IconChar.Users.ToBitmap(IconFont.Auto, 28, Color.White);

        }
    }
}
