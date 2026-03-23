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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public string GirenAdmin = "";

        private void Form2_Load(object sender, EventArgs e)
        {
            SqlBaglantisi bgl = new SqlBaglantisi();

            try
            {

                SqlCommand komut1 = new SqlCommand("SELECT COUNT(*) FROM Kitaplar", bgl.baglanti());
                lblToplamKitap.Text = komut1.ExecuteScalar().ToString();

                SqlCommand komut2 = new SqlCommand("SELECT COUNT(*) FROM Uyeler", bgl.baglanti());
                lblAktifUye.Text = komut2.ExecuteScalar().ToString();

                SqlCommand komut3 = new SqlCommand("SELECT COUNT(*) FROM OduncIslemleri WHERE IadeEdildiMi = 0", bgl.baglanti());
                lblEmanetKitap.Text = komut3.ExecuteScalar().ToString();

                SqlCommand komut4 = new SqlCommand("SELECT COUNT(*) FROM OduncIslemleri WHERE IadeEdildiMi = 0 AND TeslimEdilmesiGerekenTarih < GETDATE()", bgl.baglanti());
                lblGecikenKitap.Text = komut4.ExecuteScalar().ToString();
            }
            catch (Exception hata)
            {
                MessageBox.Show("İstatistikler yüklenirken bir sorun oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnKitapIslemleri_Click(object sender, EventArgs e)
        {
            Form3 frmKitap = new Form3();
            frmKitap.ShowDialog();
        }

        private void btnUyeİslemleri_Click(object sender, EventArgs e)
        {
            Form4 frmUye = new Form4();
            frmUye.ShowDialog();
        }

        private void btnOdunc_Click(object sender, EventArgs e)
        {
            Form5 frmOdunc = new Form5();
            frmOdunc.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cikis = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Güvenli Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cikis == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            Form9 frmAyar = new Form9();
            frmAyar.AktifAdmin = GirenAdmin;
            frmAyar.Show();
        }

        private void btnCezaIslemleri_Click(object sender, EventArgs e)
        {
            Form10 frmCeza = new Form10();
            frmCeza.Show();
        }
    }
    
}
