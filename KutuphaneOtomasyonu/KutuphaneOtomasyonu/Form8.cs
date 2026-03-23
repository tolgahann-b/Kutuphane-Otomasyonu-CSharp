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
    public partial class Form8 : Form
    {
        public string GelenTC = "";
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            txtTcNo.Text = GelenTC;

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();

                SqlCommand komutGetir = new SqlCommand("SELECT Ad, Soyad, Telefon, Sifre FROM Uyeler WHERE TCNo = @p1", bgl.baglanti());
                komutGetir.Parameters.AddWithValue("@p1", GelenTC);

                SqlDataReader dr = komutGetir.ExecuteReader();

                while (dr.Read())
                {
                    txtAdSoyad.Text = dr["Ad"].ToString() + " " + dr["Soyad"].ToString();

                    txtTelefon.Text = dr["Telefon"].ToString();
                    txtSifre.Text = dr["Sifre"].ToString();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bilgiler getirilirken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTelefon.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Telefon ve Şifre alanları boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutGuncelle = new SqlCommand("UPDATE Uyeler SET Telefon = @p1, Sifre = @p2 WHERE TCNo = @p3", bgl.baglanti());

                komutGuncelle.Parameters.AddWithValue("@p1", txtTelefon.Text);
                komutGuncelle.Parameters.AddWithValue("@p2", txtSifre.Text);
                komutGuncelle.Parameters.AddWithValue("@p3", GelenTC);
                komutGuncelle.ExecuteNonQuery();

                MessageBox.Show("Profil bilgileriniz başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
