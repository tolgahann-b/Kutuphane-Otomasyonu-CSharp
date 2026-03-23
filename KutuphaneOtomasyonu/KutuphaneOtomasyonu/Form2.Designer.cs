namespace KutuphaneOtomasyonu
{
    partial class Form2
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnAyarlar = new System.Windows.Forms.Button();
            this.btnOdunc = new System.Windows.Forms.Button();
            this.btnUyeİslemleri = new System.Windows.Forms.Button();
            this.btnKitapIslemleri = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lblGecikenKitap = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblEmanetKitap = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblAktifUye = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblToplamKitap = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCezaIslemleri = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel1.Controls.Add(this.btnCezaIslemleri);
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.btnAyarlar);
            this.panel1.Controls.Add(this.btnOdunc);
            this.panel1.Controls.Add(this.btnUyeİslemleri);
            this.panel1.Controls.Add(this.btnKitapIslemleri);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 561);
            this.panel1.TabIndex = 0;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(0, 511);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCikis.Size = new System.Drawing.Size(220, 50);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "🚪 Çıkış Yap";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnAyarlar
            // 
            this.btnAyarlar.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnAyarlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAyarlar.FlatAppearance.BorderSize = 0;
            this.btnAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnAyarlar.Location = new System.Drawing.Point(0, 150);
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAyarlar.Size = new System.Drawing.Size(220, 50);
            this.btnAyarlar.TabIndex = 3;
            this.btnAyarlar.Text = "⚙️ Ayarlar";
            this.btnAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAyarlar.UseVisualStyleBackColor = false;
            this.btnAyarlar.Click += new System.EventHandler(this.btnAyarlar_Click);
            // 
            // btnOdunc
            // 
            this.btnOdunc.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnOdunc.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOdunc.FlatAppearance.BorderSize = 0;
            this.btnOdunc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdunc.ForeColor = System.Drawing.Color.White;
            this.btnOdunc.Location = new System.Drawing.Point(0, 100);
            this.btnOdunc.Name = "btnOdunc";
            this.btnOdunc.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOdunc.Size = new System.Drawing.Size(220, 50);
            this.btnOdunc.TabIndex = 2;
            this.btnOdunc.Text = "🔄 Ödünç / İade";
            this.btnOdunc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdunc.UseVisualStyleBackColor = false;
            this.btnOdunc.Click += new System.EventHandler(this.btnOdunc_Click);
            // 
            // btnUyeİslemleri
            // 
            this.btnUyeİslemleri.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnUyeİslemleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUyeİslemleri.FlatAppearance.BorderSize = 0;
            this.btnUyeİslemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeİslemleri.ForeColor = System.Drawing.Color.White;
            this.btnUyeİslemleri.Location = new System.Drawing.Point(0, 50);
            this.btnUyeİslemleri.Name = "btnUyeİslemleri";
            this.btnUyeİslemleri.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnUyeİslemleri.Size = new System.Drawing.Size(220, 50);
            this.btnUyeİslemleri.TabIndex = 1;
            this.btnUyeİslemleri.Text = "👥 Üye İşlemleri";
            this.btnUyeİslemleri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUyeİslemleri.UseVisualStyleBackColor = false;
            this.btnUyeİslemleri.Click += new System.EventHandler(this.btnUyeİslemleri_Click);
            // 
            // btnKitapIslemleri
            // 
            this.btnKitapIslemleri.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnKitapIslemleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKitapIslemleri.FlatAppearance.BorderSize = 0;
            this.btnKitapIslemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitapIslemleri.ForeColor = System.Drawing.Color.White;
            this.btnKitapIslemleri.Location = new System.Drawing.Point(0, 0);
            this.btnKitapIslemleri.Name = "btnKitapIslemleri";
            this.btnKitapIslemleri.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnKitapIslemleri.Size = new System.Drawing.Size(220, 50);
            this.btnKitapIslemleri.TabIndex = 0;
            this.btnKitapIslemleri.Text = "📚 Kitap İşlemleri";
            this.btnKitapIslemleri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKitapIslemleri.UseVisualStyleBackColor = false;
            this.btnKitapIslemleri.Click += new System.EventHandler(this.btnKitapIslemleri_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(220, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(764, 60);
            this.panel2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(20, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "İSTATİSTİKLER";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.panel7);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(220, 60);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(764, 501);
            this.panel3.TabIndex = 2;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Crimson;
            this.panel7.Controls.Add(this.lblGecikenKitap);
            this.panel7.Controls.Add(this.label5);
            this.panel7.Location = new System.Drawing.Point(415, 295);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(220, 120);
            this.panel7.TabIndex = 3;
            // 
            // lblGecikenKitap
            // 
            this.lblGecikenKitap.AutoSize = true;
            this.lblGecikenKitap.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblGecikenKitap.ForeColor = System.Drawing.Color.White;
            this.lblGecikenKitap.Location = new System.Drawing.Point(15, 50);
            this.lblGecikenKitap.Name = "lblGecikenKitap";
            this.lblGecikenKitap.Size = new System.Drawing.Size(44, 51);
            this.lblGecikenKitap.TabIndex = 1;
            this.lblGecikenKitap.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(15, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 21);
            this.label5.TabIndex = 0;
            this.label5.Text = "Geciken Kitaplar";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Goldenrod;
            this.panel6.Controls.Add(this.lblEmanetKitap);
            this.panel6.Controls.Add(this.label4);
            this.panel6.Location = new System.Drawing.Point(145, 295);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(220, 120);
            this.panel6.TabIndex = 2;
            // 
            // lblEmanetKitap
            // 
            this.lblEmanetKitap.AutoSize = true;
            this.lblEmanetKitap.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblEmanetKitap.ForeColor = System.Drawing.Color.White;
            this.lblEmanetKitap.Location = new System.Drawing.Point(15, 50);
            this.lblEmanetKitap.Name = "lblEmanetKitap";
            this.lblEmanetKitap.Size = new System.Drawing.Size(44, 51);
            this.lblEmanetKitap.TabIndex = 1;
            this.lblEmanetKitap.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Goldenrod;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(15, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 21);
            this.label4.TabIndex = 0;
            this.label4.Text = "Emanet Kitaplar";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panel5.Controls.Add(this.lblAktifUye);
            this.panel5.Controls.Add(this.label3);
            this.panel5.Location = new System.Drawing.Point(415, 125);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(220, 120);
            this.panel5.TabIndex = 2;
            // 
            // lblAktifUye
            // 
            this.lblAktifUye.AutoSize = true;
            this.lblAktifUye.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAktifUye.ForeColor = System.Drawing.Color.White;
            this.lblAktifUye.Location = new System.Drawing.Point(15, 50);
            this.lblAktifUye.Name = "lblAktifUye";
            this.lblAktifUye.Size = new System.Drawing.Size(44, 51);
            this.lblAktifUye.TabIndex = 1;
            this.lblAktifUye.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(15, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Aktif Üyeler";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.SteelBlue;
            this.panel4.Controls.Add(this.lblToplamKitap);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(145, 125);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(220, 120);
            this.panel4.TabIndex = 0;
            // 
            // lblToplamKitap
            // 
            this.lblToplamKitap.AutoSize = true;
            this.lblToplamKitap.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblToplamKitap.ForeColor = System.Drawing.Color.White;
            this.lblToplamKitap.Location = new System.Drawing.Point(15, 50);
            this.lblToplamKitap.Name = "lblToplamKitap";
            this.lblToplamKitap.Size = new System.Drawing.Size(44, 51);
            this.lblToplamKitap.TabIndex = 1;
            this.lblToplamKitap.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Toplam Kitap";
            // 
            // btnCezaIslemleri
            // 
            this.btnCezaIslemleri.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCezaIslemleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCezaIslemleri.FlatAppearance.BorderSize = 0;
            this.btnCezaIslemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCezaIslemleri.ForeColor = System.Drawing.Color.White;
            this.btnCezaIslemleri.Location = new System.Drawing.Point(0, 200);
            this.btnCezaIslemleri.Name = "btnCezaIslemleri";
            this.btnCezaIslemleri.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCezaIslemleri.Size = new System.Drawing.Size(220, 50);
            this.btnCezaIslemleri.TabIndex = 5;
            this.btnCezaIslemleri.Text = "💰 Ceza İşlemleri";
            this.btnCezaIslemleri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCezaIslemleri.UseVisualStyleBackColor = false;
            this.btnCezaIslemleri.Click += new System.EventHandler(this.btnCezaIslemleri_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Otomasyonu - İstatistikler";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnKitapIslemleri;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnAyarlar;
        private System.Windows.Forms.Button btnOdunc;
        private System.Windows.Forms.Button btnUyeİslemleri;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblAktifUye;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblToplamKitap;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label lblGecikenKitap;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblEmanetKitap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCezaIslemleri;
    }
}