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
    public partial class Form7 : Form
    {
        public string KullaniciTC = "";
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();

                SqlDataAdapter daKitaplar = new SqlDataAdapter("SELECT KitapAdi, Yazar, SayfaSayisi FROM Kitaplar", bgl.baglanti());
                DataTable dtKitaplar = new DataTable();
                daKitaplar.Fill(dtKitaplar);
                dgvTumKitaplar.DataSource = dtKitaplar;

                string sorguEmanet = @"SELECT K.KitapAdi, O.VerilisTarihi, O.TeslimEdilmesiGerekenTarih, 
                               CASE WHEN O.IadeEdildiMi = 0 THEN 'Emanette' ELSE 'Teslim Edildi' END AS Durum 
                               FROM OduncIslemleri O 
                               INNER JOIN Kitaplar K ON O.KitapID = K.KitapID 
                               INNER JOIN Uyeler U ON O.UyeID = U.UyeID 
                               WHERE U.TCNo = @p1";

                SqlCommand komutEmanet = new SqlCommand(sorguEmanet, bgl.baglanti());
                komutEmanet.Parameters.AddWithValue("@p1", KullaniciTC);

                SqlDataAdapter daEmanet = new SqlDataAdapter(komutEmanet);
                DataTable dtEmanet = new DataTable();
                daEmanet.Fill(dtEmanet);
                dgvEmanetlerim.DataSource = dtEmanet;
            }
            catch(Exception hata)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istediğinize emin misiniz?", "Güvenli Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void btnProfilim_Click(object sender, EventArgs e)
        {
            Form8 frmAyar = new Form8();
            frmAyar.GelenTC = KullaniciTC;
            frmAyar.ShowDialog();
        }
    }
}
