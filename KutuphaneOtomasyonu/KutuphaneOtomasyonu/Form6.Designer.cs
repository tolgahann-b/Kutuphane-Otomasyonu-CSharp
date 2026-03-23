namespace KutuphaneOtomasyonu
{
    partial class Form6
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
            this.lnkLblOgrenciyonlendir = new System.Windows.Forms.LinkLabel();
            this.btnUyeGiris = new System.Windows.Forms.Button();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtTcNo = new System.Windows.Forms.TextBox();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lnkLblOgrenciyonlendir
            // 
            this.lnkLblOgrenciyonlendir.AutoSize = true;
            this.lnkLblOgrenciyonlendir.Location = new System.Drawing.Point(94, 385);
            this.lnkLblOgrenciyonlendir.Name = "lnkLblOgrenciyonlendir";
            this.lnkLblOgrenciyonlendir.Size = new System.Drawing.Size(188, 13);
            this.lnkLblOgrenciyonlendir.TabIndex = 13;
            this.lnkLblOgrenciyonlendir.TabStop = true;
            this.lnkLblOgrenciyonlendir.Text = "Yönetici / Personel Girişi İçin Tıklayınız";
            this.lnkLblOgrenciyonlendir.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLblOgrenciyonlendir_LinkClicked);
            // 
            // btnUyeGiris
            // 
            this.btnUyeGiris.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUyeGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyeGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeGiris.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUyeGiris.ForeColor = System.Drawing.Color.White;
            this.btnUyeGiris.Location = new System.Drawing.Point(50, 310);
            this.btnUyeGiris.Name = "btnUyeGiris";
            this.btnUyeGiris.Size = new System.Drawing.Size(280, 45);
            this.btnUyeGiris.TabIndex = 12;
            this.btnUyeGiris.Text = "GİRİŞ YAP";
            this.btnUyeGiris.UseVisualStyleBackColor = false;
            this.btnUyeGiris.Click += new System.EventHandler(this.btnUyeGiris_Click);
            // 
            // txtSifre
            // 
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSifre.Location = new System.Drawing.Point(50, 240);
            this.txtSifre.Multiline = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(280, 30);
            this.txtSifre.TabIndex = 11;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifre.Location = new System.Drawing.Point(50, 210);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(40, 17);
            this.lblSifre.TabIndex = 10;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtTcNo
            // 
            this.txtTcNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTcNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTcNo.Location = new System.Drawing.Point(50, 150);
            this.txtTcNo.MaxLength = 11;
            this.txtTcNo.Multiline = true;
            this.txtTcNo.Name = "txtTcNo";
            this.txtTcNo.Size = new System.Drawing.Size(280, 30);
            this.txtTcNo.TabIndex = 9;
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullanici.Location = new System.Drawing.Point(50, 120);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(134, 17);
            this.lblKullanici.TabIndex = 8;
            this.lblKullanici.Text = "TC Kimlik Numarası:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(384, 80);
            this.panel1.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(100, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "ÖĞRENCİ GİRİŞİ";
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(384, 461);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lnkLblOgrenciyonlendir);
            this.Controls.Add(this.btnUyeGiris);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtTcNo);
            this.Controls.Add(this.lblKullanici);
            this.MaximizeBox = false;
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Otomasyonu - Üye Giriş";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel lnkLblOgrenciyonlendir;
        private System.Windows.Forms.Button btnUyeGiris;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtTcNo;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}