using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BEMS
{
    public partial class Form_Pegawai : Form
    {
        public Form_Pegawai()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_keluar_Click(object sender, EventArgs e)
        {
            Form_Menu formmenu = new Form_Menu();
            formmenu.Show();
        }

        private void Form_Pegawai_Load(object sender, EventArgs e)
        {

        }
    }
}
