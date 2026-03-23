using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komut = new SqlCommand("SELECT * FROM Yoneticiler WHERE KullaniciAdi=@p1 AND Sifre=@p2", bgl.baglanti());

                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Giriş Başarılı! Sisteme yönlendiriliyorsunuz...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);                    
                    Form2 frmAnaMenu = new Form2();
                    frmAnaMenu.GirenAdmin = txtKullaniciAdi.Text;
                    frmAnaMenu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + hata.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void lnkLblOgrenciyonlendir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 FrmUyeGiris = new Form6();
            FrmUyeGiris.Show();
            this.Hide();
        }
    }
}
