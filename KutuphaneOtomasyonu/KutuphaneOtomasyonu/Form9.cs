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
    public partial class Form9 : Form
    {
        public string AktifAdmin = "";
        public Form9()
        {
            InitializeComponent();
        }
        private void PersonelleriListele()
        {
            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlDataAdapter da = new SqlDataAdapter("SELECT ID, KullaniciAdi, Yetki FROM Yoneticiler", bgl.baglanti());
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPersoneller.DataSource = dt;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Personeller listelenirken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            PersonelleriListele();
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtPersonelSifre.Text) || cmbYetki.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Kullanıcı Adı, Şifre ve Yetki Türü alanlarını eksiksiz doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutEkle = new SqlCommand("INSERT INTO Yoneticiler (KullaniciAdi, Sifre, Yetki) VALUES (@p1, @p2, @p3)", bgl.baglanti());
                komutEkle.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                komutEkle.Parameters.AddWithValue("@p2", txtPersonelSifre.Text);
                komutEkle.Parameters.AddWithValue("@p3", cmbYetki.SelectedItem.ToString());

                komutEkle.ExecuteNonQuery();

                MessageBox.Show("Yeni personel sisteme başarıyla eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PersonelleriListele();

                txtKullaniciAdi.Clear();
                txtPersonelSifre.Clear();
                cmbYetki.SelectedIndex = -1;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Personel eklenirken bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSifreGuncelle_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtEskiSifre.Text) || string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen eski ve yeni şifrenizi eksiksiz girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutKontrol = new SqlCommand("SELECT * FROM Yoneticiler WHERE KullaniciAdi = @p1 AND Sifre = @p2", bgl.baglanti());
                komutKontrol.Parameters.AddWithValue("@p1", AktifAdmin);
                komutKontrol.Parameters.AddWithValue("@p2", txtEskiSifre.Text);

                SqlDataReader dr = komutKontrol.ExecuteReader();

                if(dr.Read())
                {
                    dr.Close();

                    SqlCommand komutGuncelle = new SqlCommand("UPDATE Yoneticiler SET Sifre = @yeni WHERE KullaniciAdi = @kullanici", bgl.baglanti());
                    komutGuncelle.Parameters.AddWithValue("@yeni", txtYeniSifre.Text);
                    komutGuncelle.Parameters.AddWithValue("@kullanici", AktifAdmin);

                    komutGuncelle.ExecuteNonQuery();

                    MessageBox.Show("Şifreniz başarıyla güncellendi! Bir sonraki girişinizde yeni şifrenizi kullanabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtEskiSifre.Clear();
                    txtYeniSifre.Clear();
                }
                else
                {
                    MessageBox.Show("Eski şifrenizi yanlış girdiniz! Lütfen tekrar deneyiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception hata)
            {
                MessageBox.Show("Şifre güncellenirken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtYedekYolu.Text = fbd.SelectedPath;
            }
        }

        private void btnYedekle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYedekYolu.Text))
            {
                MessageBox.Show("Lütfen önce yedeğin kaydedileceği klasörü seçin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();

                string veritabaniAdi = "KutuphaneOtomasyonu";
                string zamanDamgasi = DateTime.Now.ToString("yyyMMdd_HHmmss");
                string yedeklenecekYer = txtYedekYolu.Text + "\\" + veritabaniAdi + "_" + zamanDamgasi + ".bak";

                string sqlSorgu = "BACKUP DATABASE " + veritabaniAdi + " TO DISK = '" + yedeklenecekYer + "'";

                SqlCommand komutYedekle = new SqlCommand(sqlSorgu, bgl.baglanti());
                komutYedekle.ExecuteNonQuery();

                MessageBox.Show("Sistem yedeği başarıyla alındı!\n\nDosya: " + yedeklenecekYer, "Güvenlik Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtYedekYolu.Clear();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Yedekleme Başarısız oldu. (Masaüstü gibi bir klasör seçmeyi deneyin)\nHata:" + hata.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
