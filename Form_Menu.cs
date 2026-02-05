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
    public partial class Form_Menu : Form
    {
        public Form_Menu()
        {
            InitializeComponent();
        }

        private void btn_pegawai_Click(object sender, EventArgs e)
        {
            Form_Pegawai formpegawai = new Form_Pegawai();
            formpegawai.Show();
        }

        private void btn_divisi_Click(object sender, EventArgs e)
        {
            Form_Divisi formdivisi = new Form_Divisi();
            formdivisi.Show();
        }

        private void btn_jabatan_Click(object sender, EventArgs e)
        {
            Form_Jabatan formjabatan = new Form_Jabatan();
            formjabatan.Show();
        }

        private void btn_gajipegawai_Click(object sender, EventArgs e)
        {
            Form_GajiPegawai formgajip = new Form_GajiPegawai();
            formgajip.Show();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {

        }

        private void btn_back_Click_1(object sender, EventArgs e)
        {
            Form_Login formlogin = new Form_Login();
            formlogin.Show();
        }
    }
}
