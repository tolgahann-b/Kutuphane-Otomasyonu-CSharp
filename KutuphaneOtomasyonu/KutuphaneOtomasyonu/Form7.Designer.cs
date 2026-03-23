namespace KutuphaneOtomasyonu
{
    partial class Form7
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
            this.btnProfilim = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTumKitaplar = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvEmanetlerim = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumKitaplar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmanetlerim)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.btnProfilim);
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(984, 70);
            this.panel1.TabIndex = 0;
            // 
            // btnProfilim
            // 
            this.btnProfilim.BackColor = System.Drawing.Color.Goldenrod;
            this.btnProfilim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfilim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfilim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnProfilim.ForeColor = System.Drawing.Color.White;
            this.btnProfilim.Location = new System.Drawing.Point(690, 18);
            this.btnProfilim.Name = "btnProfilim";
            this.btnProfilim.Size = new System.Drawing.Size(140, 35);
            this.btnProfilim.TabIndex = 2;
            this.btnProfilim.Text = "⚙️ Profil Ayarları";
            this.btnProfilim.UseVisualStyleBackColor = false;
            this.btnProfilim.Click += new System.EventHandler(this.btnProfilim_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Crimson;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(850, 18);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(120, 35);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "Güvenli Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(331, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "ÖĞRENCİ KÜTÜPHANE PANELİ";
            // 
            // dgvTumKitaplar
            // 
            this.dgvTumKitaplar.AllowUserToAddRows = false;
            this.dgvTumKitaplar.AllowUserToDeleteRows = false;
            this.dgvTumKitaplar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTumKitaplar.BackgroundColor = System.Drawing.Color.White;
            this.dgvTumKitaplar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTumKitaplar.Location = new System.Drawing.Point(30, 125);
            this.dgvTumKitaplar.Name = "dgvTumKitaplar";
            this.dgvTumKitaplar.Size = new System.Drawing.Size(920, 200);
            this.dgvTumKitaplar.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(283, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "📚 Kütüphanemizdeki Tüm Kitaplar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(30, 340);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(349, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "📖 Üzerimdeki Emanetler ve Teslim Tarihleri";
            // 
            // dgvEmanetlerim
            // 
            this.dgvEmanetlerim.AllowUserToAddRows = false;
            this.dgvEmanetlerim.AllowUserToDeleteRows = false;
            this.dgvEmanetlerim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmanetlerim.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmanetlerim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmanetlerim.Location = new System.Drawing.Point(30, 375);
            this.dgvEmanetlerim.Name = "dgvEmanetlerim";
            this.dgvEmanetlerim.Size = new System.Drawing.Size(920, 180);
            this.dgvEmanetlerim.TabIndex = 4;
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.dgvEmanetlerim);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvTumKitaplar);
            this.Controls.Add(this.panel1);
            this.Name = "Form7";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Otomasyonu - Öğrenci Kütüphane Paneli";
            this.Load += new System.EventHandler(this.Form7_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumKitaplar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmanetlerim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.DataGridView dgvTumKitaplar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvEmanetlerim;
        private System.Windows.Forms.Button btnProfilim;
    }
}