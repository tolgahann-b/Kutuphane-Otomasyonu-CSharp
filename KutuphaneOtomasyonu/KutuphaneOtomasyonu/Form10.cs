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
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }
        private void CezaliİslemleriListele()
        {
            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();

                
                string sorgu = @"SELECT 
                 O.IslemID, 
                 U.Ad + ' ' + U.Soyad AS [Üye Adı], 
                 K.KitapAdi AS [Kitap Adı], 
                 O.TeslimEdilmesiGerekenTarih AS [Son Teslim],
                 DATEDIFF(day, O.TeslimEdilmesiGerekenTarih, GETDATE()) AS [Geciken Gün]
                 FROM OduncIslemleri O
                 INNER JOIN Uyeler U ON O.UyeID = U.UyeID
                 INNER JOIN Kitaplar K ON O.KitapID = K.KitapID
                 WHERE O.IadeEdildiMi = 0 AND O.TeslimEdilmesiGerekenTarih < GETDATE()";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl.baglanti());
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                dgvCezalar.DataSource = dt;

                if (dgvCezalar.Columns.Count > 0)
                {
                    dgvCezalar.Columns["IslemID"].Visible = false;
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Cezalı işlemler listelenirken bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            CezaliİslemleriListele();
        }


        private void dgvCezalar_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvCezalar.Rows[e.RowIndex];

                lblIslemID.Text = satir.Cells["IslemID"].Value.ToString();
                lblSeciliUye.Text = satir.Cells["Üye Adı"].Value.ToString();
                lblSeciliKitap.Text = satir.Cells["Kitap Adı"].Value.ToString();

                int gecikenGun = Convert.ToInt32(satir.Cells["Geciken Gün"].Value);
                lblGecikmeGun.Text = gecikenGun.ToString() + " Gün";

                int gunlukCeza = 0;

                if (!string.IsNullOrWhiteSpace(txtGunlukCeza.Text))
                {
                    gunlukCeza = Convert.ToInt32(txtGunlukCeza.Text);
                }

                int toplamCeza = gecikenGun * gunlukCeza;

                lblToplamCeza.Text = toplamCeza.ToString() + " TL";
            }

        }

        private void btnTahsilEt_Click(object sender, EventArgs e)
        {
            if(lblIslemID.Text == "0" || string.IsNullOrWhiteSpace(lblIslemID.Text))
            {
                MessageBox.Show("Lütfen önce tablodan cezasını tahsil edeceğiniz işlemi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DialogResult cevap = MessageBox.Show(lblSeciliUye.Text + " adlı üyenin " + lblToplamCeza.Text + " tutarındaki cezası tahsil edilecek ve kitap 'İade Edildi' olarak işaretlenecek.\nOnaylıyor musunuz?", "Tahsilat Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(cevap == DialogResult.Yes)
                {
                    SqlBaglantisi bgl = new SqlBaglantisi();
                    SqlCommand komutGuncelle = new SqlCommand("UPDATE OduncIslemleri SET IadeEdildiMi = 1 WHERE IslemID = @p1", bgl.baglanti());
                    komutGuncelle.Parameters.AddWithValue("@p1", lblIslemID.Text);
                    komutGuncelle.ExecuteNonQuery();

                    MessageBox.Show("Tahsilat başarıyla tamamlandı ve kitap kütüphaneye iade alındı!", "Kasa İşlemi Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblIslemID.Text = "0";
                    lblSeciliUye.Text = "...";
                    lblSeciliKitap.Text = "...";
                    lblGecikmeGun.Text = "0 Gün";
                    lblToplamCeza.Text = "0 TL";

                    CezaliİslemleriListele();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Tahsilat işlemi sırasında hata kasa hatası oluştu: " + hata.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
