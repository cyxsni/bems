
namespace BEMS
{
    partial class Form_Pegawai
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtidpegawai = new System.Windows.Forms.TextBox();
            this.txtnamapegawai = new System.Windows.Forms.TextBox();
            this.txtiddivisi = new System.Windows.Forms.TextBox();
            this.txtidjabatan = new System.Windows.Forms.TextBox();
            this.txttempatlahir = new System.Windows.Forms.TextBox();
            this.txttanggallahir = new System.Windows.Forms.TextBox();
            this.txtalamat = new System.Windows.Forms.TextBox();
            this.btn_tambah = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_hapus = new System.Windows.Forms.Button();
            this.btn_keluar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.id_pegawai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nama_pegawai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_divisi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_jabatan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tempat_lahir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tanggal_lahir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alamat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numusia = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numusia)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(183, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "ID PEGAWAI:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(183, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "NAMA PEGAWAI:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(183, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 20);
            this.label4.TabIndex = 13;
            this.label4.Text = "ID DIVISI:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(184, 236);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "ID JABATAN:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(183, 279);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "USIA:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(183, 318);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(149, 20);
            this.label7.TabIndex = 16;
            this.label7.Text = "TEMPAT LAHIR:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(183, 353);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(163, 20);
            this.label8.TabIndex = 17;
            this.label8.Text = "TANGGAL LAHIR:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(183, 393);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 20);
            this.label9.TabIndex = 18;
            this.label9.Text = "ALAMAT:";
            // 
            // txtidpegawai
            // 
            this.txtidpegawai.Location = new System.Drawing.Point(361, 123);
            this.txtidpegawai.Name = "txtidpegawai";
            this.txtidpegawai.Size = new System.Drawing.Size(145, 22);
            this.txtidpegawai.TabIndex = 19;
            // 
            // txtnamapegawai
            // 
            this.txtnamapegawai.Location = new System.Drawing.Point(361, 161);
            this.txtnamapegawai.Name = "txtnamapegawai";
            this.txtnamapegawai.Size = new System.Drawing.Size(260, 22);
            this.txtnamapegawai.TabIndex = 20;
            // 
            // txtiddivisi
            // 
            this.txtiddivisi.Location = new System.Drawing.Point(361, 196);
            this.txtiddivisi.Name = "txtiddivisi";
            this.txtiddivisi.Size = new System.Drawing.Size(145, 22);
            this.txtiddivisi.TabIndex = 21;
            // 
            // txtidjabatan
            // 
            this.txtidjabatan.Location = new System.Drawing.Point(361, 234);
            this.txtidjabatan.Name = "txtidjabatan";
            this.txtidjabatan.Size = new System.Drawing.Size(145, 22);
            this.txtidjabatan.TabIndex = 22;
            // 
            // txttempatlahir
            // 
            this.txttempatlahir.Location = new System.Drawing.Point(361, 316);
            this.txttempatlahir.Name = "txttempatlahir";
            this.txttempatlahir.Size = new System.Drawing.Size(260, 22);
            this.txttempatlahir.TabIndex = 24;
            // 
            // txttanggallahir
            // 
            this.txttanggallahir.Location = new System.Drawing.Point(361, 351);
            this.txttanggallahir.Name = "txttanggallahir";
            this.txttanggallahir.Size = new System.Drawing.Size(260, 22);
            this.txttanggallahir.TabIndex = 25;
            // 
            // txtalamat
            // 
            this.txtalamat.Location = new System.Drawing.Point(361, 391);
            this.txtalamat.Name = "txtalamat";
            this.txtalamat.Size = new System.Drawing.Size(260, 22);
            this.txtalamat.TabIndex = 26;
            // 
            // btn_tambah
            // 
            this.btn_tambah.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_tambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tambah.ForeColor = System.Drawing.Color.Transparent;
            this.btn_tambah.Location = new System.Drawing.Point(103, 442);
            this.btn_tambah.Name = "btn_tambah";
            this.btn_tambah.Size = new System.Drawing.Size(114, 40);
            this.btn_tambah.TabIndex = 31;
            this.btn_tambah.Text = "TAMBAH";
            this.btn_tambah.UseVisualStyleBackColor = false;
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.ForeColor = System.Drawing.Color.Transparent;
            this.btn_update.Location = new System.Drawing.Point(260, 442);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(114, 40);
            this.btn_update.TabIndex = 32;
            this.btn_update.Text = "UPDATE";
            this.btn_update.UseVisualStyleBackColor = false;
            // 
            // btn_hapus
            // 
            this.btn_hapus.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_hapus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_hapus.ForeColor = System.Drawing.Color.Transparent;
            this.btn_hapus.Location = new System.Drawing.Point(419, 442);
            this.btn_hapus.Name = "btn_hapus";
            this.btn_hapus.Size = new System.Drawing.Size(114, 40);
            this.btn_hapus.TabIndex = 33;
            this.btn_hapus.Text = "HAPUS";
            this.btn_hapus.UseVisualStyleBackColor = false;
            // 
            // btn_keluar
            // 
            this.btn_keluar.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_keluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_keluar.ForeColor = System.Drawing.Color.Transparent;
            this.btn_keluar.Location = new System.Drawing.Point(579, 442);
            this.btn_keluar.Name = "btn_keluar";
            this.btn_keluar.Size = new System.Drawing.Size(114, 40);
            this.btn_keluar.TabIndex = 34;
            this.btn_keluar.Text = "KELUAR";
            this.btn_keluar.UseVisualStyleBackColor = false;
            this.btn_keluar.Click += new System.EventHandler(this.btn_keluar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_pegawai,
            this.nama_pegawai,
            this.id_divisi,
            this.id_jabatan,
            this.usia,
            this.tempat_lahir,
            this.tanggal_lahir,
            this.alamat});
            this.dataGridView1.Location = new System.Drawing.Point(0, 499);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(801, 270);
            this.dataGridView1.TabIndex = 35;
            // 
            // id_pegawai
            // 
            this.id_pegawai.HeaderText = "ID PEGAWAI";
            this.id_pegawai.MinimumWidth = 6;
            this.id_pegawai.Name = "id_pegawai";
            this.id_pegawai.Width = 125;
            // 
            // nama_pegawai
            // 
            this.nama_pegawai.HeaderText = "NAMA PEGAWAI";
            this.nama_pegawai.MinimumWidth = 6;
            this.nama_pegawai.Name = "nama_pegawai";
            this.nama_pegawai.Width = 125;
            // 
            // id_divisi
            // 
            this.id_divisi.HeaderText = "ID DIVISI";
            this.id_divisi.MinimumWidth = 6;
            this.id_divisi.Name = "id_divisi";
            this.id_divisi.Width = 125;
            // 
            // id_jabatan
            // 
            this.id_jabatan.HeaderText = "ID JABATAN";
            this.id_jabatan.MinimumWidth = 6;
            this.id_jabatan.Name = "id_jabatan";
            this.id_jabatan.Width = 125;
            // 
            // usia
            // 
            this.usia.HeaderText = "USIA";
            this.usia.MinimumWidth = 6;
            this.usia.Name = "usia";
            this.usia.Width = 125;
            // 
            // tempat_lahir
            // 
            this.tempat_lahir.HeaderText = "TEMPAT LAHIR";
            this.tempat_lahir.MinimumWidth = 6;
            this.tempat_lahir.Name = "tempat_lahir";
            this.tempat_lahir.Width = 125;
            // 
            // tanggal_lahir
            // 
            this.tanggal_lahir.HeaderText = "TANGGAL LAHIR";
            this.tanggal_lahir.MinimumWidth = 6;
            this.tanggal_lahir.Name = "tanggal_lahir";
            this.tanggal_lahir.Width = 125;
            // 
            // alamat
            // 
            this.alamat.HeaderText = "ALAMAT";
            this.alamat.MinimumWidth = 6;
            this.alamat.Name = "alamat";
            this.alamat.Width = 125;
            // 
            // numusia
            // 
            this.numusia.Location = new System.Drawing.Point(361, 277);
            this.numusia.Name = "numusia";
            this.numusia.Size = new System.Drawing.Size(120, 22);
            this.numusia.TabIndex = 36;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bell Gothic Std Light", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(158, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(499, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "BANK EMPLOYEE MANAGEMENT SYSTEM";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(802, 104);
            this.panel1.TabIndex = 10;
            // 
            // Form_Pegawai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 767);
            this.Controls.Add(this.numusia);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_keluar);
            this.Controls.Add(this.btn_hapus);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.btn_tambah);
            this.Controls.Add(this.txtalamat);
            this.Controls.Add(this.txttanggallahir);
            this.Controls.Add(this.txttempatlahir);
            this.Controls.Add(this.txtidjabatan);
            this.Controls.Add(this.txtiddivisi);
            this.Controls.Add(this.txtnamapegawai);
            this.Controls.Add(this.txtidpegawai);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Form_Pegawai";
            this.Text = "Form_Pegawai";
            this.Load += new System.EventHandler(this.Form_Pegawai_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numusia)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtidpegawai;
        private System.Windows.Forms.TextBox txtnamapegawai;
        private System.Windows.Forms.TextBox txtiddivisi;
        private System.Windows.Forms.TextBox txtidjabatan;
        private System.Windows.Forms.TextBox txttempatlahir;
        private System.Windows.Forms.TextBox txttanggallahir;
        private System.Windows.Forms.TextBox txtalamat;
        private System.Windows.Forms.Button btn_tambah;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_hapus;
        private System.Windows.Forms.Button btn_keluar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_pegawai;
        private System.Windows.Forms.DataGridViewTextBoxColumn nama_pegawai;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_divisi;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_jabatan;
        private System.Windows.Forms.DataGridViewTextBoxColumn usia;
        private System.Windows.Forms.DataGridViewTextBoxColumn tempat_lahir;
        private System.Windows.Forms.DataGridViewTextBoxColumn tanggal_lahir;
        private System.Windows.Forms.DataGridViewTextBoxColumn alamat;
        private System.Windows.Forms.NumericUpDown numusia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
    }
}