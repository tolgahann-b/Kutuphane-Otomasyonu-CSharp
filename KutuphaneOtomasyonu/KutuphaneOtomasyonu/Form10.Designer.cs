namespace KutuphaneOtomasyonu
{
    partial class Form10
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
            this.gbTahsilat = new System.Windows.Forms.GroupBox();
            this.btnTahsilEt = new System.Windows.Forms.Button();
            this.lblIslemID = new System.Windows.Forms.Label();
            this.lblToplamCeza = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblGecikmeGun = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSeciliKitap = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSeciliUye = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.gbKural = new System.Windows.Forms.GroupBox();
            this.txtGunlukCeza = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvCezalar = new System.Windows.Forms.DataGridView();
            this.gbTahsilat.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gbKural.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCezalar)).BeginInit();
            this.SuspendLayout();
            // 
            // gbTahsilat
            // 
            this.gbTahsilat.Controls.Add(this.btnTahsilEt);
            this.gbTahsilat.Controls.Add(this.lblIslemID);
            this.gbTahsilat.Controls.Add(this.lblToplamCeza);
            this.gbTahsilat.Controls.Add(this.label6);
            this.gbTahsilat.Controls.Add(this.lblGecikmeGun);
            this.gbTahsilat.Controls.Add(this.label5);
            this.gbTahsilat.Controls.Add(this.lblSeciliKitap);
            this.gbTahsilat.Controls.Add(this.label4);
            this.gbTahsilat.Controls.Add(this.lblSeciliUye);
            this.gbTahsilat.Controls.Add(this.label3);
            this.gbTahsilat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbTahsilat.Location = new System.Drawing.Point(20, 205);
            this.gbTahsilat.Name = "gbTahsilat";
            this.gbTahsilat.Size = new System.Drawing.Size(280, 370);
            this.gbTahsilat.TabIndex = 0;
            this.gbTahsilat.TabStop = false;
            this.gbTahsilat.Text = "Tahsilat Fişi (Seçili İşlem)";
            // 
            // btnTahsilEt
            // 
            this.btnTahsilEt.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnTahsilEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTahsilEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTahsilEt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTahsilEt.ForeColor = System.Drawing.Color.White;
            this.btnTahsilEt.Location = new System.Drawing.Point(20, 310);
            this.btnTahsilEt.Name = "btnTahsilEt";
            this.btnTahsilEt.Size = new System.Drawing.Size(240, 45);
            this.btnTahsilEt.TabIndex = 3;
            this.btnTahsilEt.Text = "💵 CEZAYI TAHSİL ET";
            this.btnTahsilEt.UseVisualStyleBackColor = false;
            this.btnTahsilEt.Click += new System.EventHandler(this.btnTahsilEt_Click);
            // 
            // lblIslemID
            // 
            this.lblIslemID.AutoSize = true;
            this.lblIslemID.Location = new System.Drawing.Point(230, 20);
            this.lblIslemID.Name = "lblIslemID";
            this.lblIslemID.Size = new System.Drawing.Size(14, 15);
            this.lblIslemID.TabIndex = 8;
            this.lblIslemID.Text = "0";
            this.lblIslemID.Visible = false;
            // 
            // lblToplamCeza
            // 
            this.lblToplamCeza.AutoSize = true;
            this.lblToplamCeza.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblToplamCeza.ForeColor = System.Drawing.Color.Crimson;
            this.lblToplamCeza.Location = new System.Drawing.Point(15, 275);
            this.lblToplamCeza.Name = "lblToplamCeza";
            this.lblToplamCeza.Size = new System.Drawing.Size(56, 30);
            this.lblToplamCeza.TabIndex = 7;
            this.lblToplamCeza.Text = "0 TL";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(15, 250);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(158, 15);
            this.label6.TabIndex = 6;
            this.label6.Text = "ÖDENECEK TOPLAM TUTAR:";
            // 
            // lblGecikmeGun
            // 
            this.lblGecikmeGun.AutoSize = true;
            this.lblGecikmeGun.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGecikmeGun.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblGecikmeGun.Location = new System.Drawing.Point(15, 205);
            this.lblGecikmeGun.Name = "lblGecikmeGun";
            this.lblGecikmeGun.Size = new System.Drawing.Size(54, 21);
            this.lblGecikmeGun.TabIndex = 5;
            this.lblGecikmeGun.Text = "0 Gün";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(15, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Gecikilen Gün Sayısı:";
            // 
            // lblSeciliKitap
            // 
            this.lblSeciliKitap.AutoSize = true;
            this.lblSeciliKitap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeciliKitap.ForeColor = System.Drawing.Color.Black;
            this.lblSeciliKitap.Location = new System.Drawing.Point(15, 135);
            this.lblSeciliKitap.Name = "lblSeciliKitap";
            this.lblSeciliKitap.Size = new System.Drawing.Size(21, 19);
            this.lblSeciliKitap.TabIndex = 3;
            this.lblSeciliKitap.Text = "...";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(15, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Gecikilen Kitap:";
            // 
            // lblSeciliUye
            // 
            this.lblSeciliUye.AutoSize = true;
            this.lblSeciliUye.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeciliUye.ForeColor = System.Drawing.Color.Black;
            this.lblSeciliUye.Location = new System.Drawing.Point(15, 65);
            this.lblSeciliUye.Name = "lblSeciliUye";
            this.lblSeciliUye.Size = new System.Drawing.Size(21, 19);
            this.lblSeciliUye.TabIndex = 1;
            this.lblSeciliUye.Text = "...";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(15, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Öğrenci / Üye Adı:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(934, 70);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(300, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "💰 CEZA VE TAHSİLAT YÖNETİMİ";
            // 
            // gbKural
            // 
            this.gbKural.Controls.Add(this.txtGunlukCeza);
            this.gbKural.Controls.Add(this.label2);
            this.gbKural.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbKural.Location = new System.Drawing.Point(20, 90);
            this.gbKural.Name = "gbKural";
            this.gbKural.Size = new System.Drawing.Size(280, 100);
            this.gbKural.TabIndex = 2;
            this.gbKural.TabStop = false;
            this.gbKural.Text = "Sistem Ceza Kuralı";
            // 
            // txtGunlukCeza
            // 
            this.txtGunlukCeza.Location = new System.Drawing.Point(180, 37);
            this.txtGunlukCeza.Name = "txtGunlukCeza";
            this.txtGunlukCeza.Size = new System.Drawing.Size(80, 23);
            this.txtGunlukCeza.TabIndex = 1;
            this.txtGunlukCeza.Text = "5";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(15, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Günlük Gecikme Bedeli (TL):";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.Crimson;
            this.label7.Location = new System.Drawing.Point(320, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(349, 17);
            this.label7.TabIndex = 3;
            this.label7.Text = "Teslim Tarihi Geçmiş ve Cezaya Düşmüş İşlemler Listesi";
            // 
            // dgvCezalar
            // 
            this.dgvCezalar.AllowUserToAddRows = false;
            this.dgvCezalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCezalar.BackgroundColor = System.Drawing.Color.White;
            this.dgvCezalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCezalar.Location = new System.Drawing.Point(320, 120);
            this.dgvCezalar.Name = "dgvCezalar";
            this.dgvCezalar.ReadOnly = true;
            this.dgvCezalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCezalar.Size = new System.Drawing.Size(600, 455);
            this.dgvCezalar.TabIndex = 4;
            this.dgvCezalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCezalar_CellClick_1);
            // 
            // Form10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(934, 581);
            this.Controls.Add(this.dgvCezalar);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbKural);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gbTahsilat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form10";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Otomasyonu - Ceza İşlemleri";
            this.Load += new System.EventHandler(this.Form10_Load);
            this.gbTahsilat.ResumeLayout(false);
            this.gbTahsilat.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbKural.ResumeLayout(false);
            this.gbKural.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCezalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbTahsilat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbKural;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSeciliKitap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSeciliUye;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtGunlukCeza;
        private System.Windows.Forms.Button btnTahsilEt;
        private System.Windows.Forms.Label lblIslemID;
        private System.Windows.Forms.Label lblToplamCeza;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblGecikmeGun;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvCezalar;
    }
}