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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void btnUyeGiris_Click(object sender, EventArgs e)
        {
            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komut = new SqlCommand("SELECT * FROM Uyeler WHERE TCNo=@p1 AND Sifre=@p2", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtTcNo.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Üye girişi başarılı. Kitap arama paneline yönlendiriliyorsunuz...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form7 frmOgrenciPanel = new Form7();
                    frmOgrenciPanel.KullaniciTC = txtTcNo.Text;
                    frmOgrenciPanel.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı TC Kimlik No veya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Giriş sırasında hata: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkLblOgrenciyonlendir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 FrmYoneticiGiris = new Form1();
            FrmYoneticiGiris.Show();
            this.Hide();
        }
    }
}
