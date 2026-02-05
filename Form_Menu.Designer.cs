
namespace BEMS
{
    partial class Form_Menu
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
            this.btn_pegawai = new System.Windows.Forms.Button();
            this.btn_divisi = new System.Windows.Forms.Button();
            this.btn_jabatan = new System.Windows.Forms.Button();
            this.btn_gajipegawai = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_back = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_pegawai
            // 
            this.btn_pegawai.BackColor = System.Drawing.Color.White;
            this.btn_pegawai.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pegawai.Location = new System.Drawing.Point(130, 309);
            this.btn_pegawai.Name = "btn_pegawai";
            this.btn_pegawai.Size = new System.Drawing.Size(186, 62);
            this.btn_pegawai.TabIndex = 10;
            this.btn_pegawai.Text = "Pegawai";
            this.btn_pegawai.UseVisualStyleBackColor = false;
            this.btn_pegawai.Click += new System.EventHandler(this.btn_pegawai_Click);
            // 
            // btn_divisi
            // 
            this.btn_divisi.BackColor = System.Drawing.Color.White;
            this.btn_divisi.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_divisi.Location = new System.Drawing.Point(130, 192);
            this.btn_divisi.Name = "btn_divisi";
            this.btn_divisi.Size = new System.Drawing.Size(186, 62);
            this.btn_divisi.TabIndex = 11;
            this.btn_divisi.Text = "Divisi";
            this.btn_divisi.UseVisualStyleBackColor = false;
            this.btn_divisi.Click += new System.EventHandler(this.btn_divisi_Click);
            // 
            // btn_jabatan
            // 
            this.btn_jabatan.BackColor = System.Drawing.Color.White;
            this.btn_jabatan.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_jabatan.Location = new System.Drawing.Point(370, 192);
            this.btn_jabatan.Name = "btn_jabatan";
            this.btn_jabatan.Size = new System.Drawing.Size(186, 62);
            this.btn_jabatan.TabIndex = 12;
            this.btn_jabatan.Text = "Jabatan";
            this.btn_jabatan.UseVisualStyleBackColor = false;
            this.btn_jabatan.Click += new System.EventHandler(this.btn_jabatan_Click);
            // 
            // btn_gajipegawai
            // 
            this.btn_gajipegawai.BackColor = System.Drawing.Color.White;
            this.btn_gajipegawai.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_gajipegawai.Location = new System.Drawing.Point(370, 309);
            this.btn_gajipegawai.Name = "btn_gajipegawai";
            this.btn_gajipegawai.Size = new System.Drawing.Size(186, 62);
            this.btn_gajipegawai.TabIndex = 13;
            this.btn_gajipegawai.Text = "Gaji Pegawai";
            this.btn_gajipegawai.UseVisualStyleBackColor = false;
            this.btn_gajipegawai.Click += new System.EventHandler(this.btn_gajipegawai_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MediumBlue;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(-4, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(699, 104);
            this.panel2.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bell Gothic Std Light", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(90, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(499, 29);
            this.label1.TabIndex = 7;
            this.label1.Text = "BANK EMPLOYEE MANAGEMENT SYSTEM";
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.MediumBlue;
            this.btn_back.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.ForeColor = System.Drawing.Color.Transparent;
            this.btn_back.Location = new System.Drawing.Point(290, 438);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(96, 40);
            this.btn_back.TabIndex = 16;
            this.btn_back.Text = "BACK";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click_1);
            // 
            // Form_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(687, 532);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btn_gajipegawai);
            this.Controls.Add(this.btn_jabatan);
            this.Controls.Add(this.btn_divisi);
            this.Controls.Add(this.btn_pegawai);
            this.Name = "Form_Menu";
            this.Text = "Menu";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_pegawai;
        private System.Windows.Forms.Button btn_divisi;
        private System.Windows.Forms.Button btn_jabatan;
        private System.Windows.Forms.Button btn_gajipegawai;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_back;
    }
}