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
    public partial class Form5 : Form
    {
        string secilenIslemID = "";
        private void Form5_Load(object sender, EventArgs e)
        {
            UyeleriGetir();
            KitaplariGetir();
            Listele();
        }
        private void Listele()
        {
            SqlBaglantisi bgl = new SqlBaglantisi();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM OduncIslemleri", bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public Form5()
        {
            InitializeComponent();
        }
        private void UyeleriGetir()
        {
            SqlBaglantisi bgl = new SqlBaglantisi();
            SqlDataAdapter da = new SqlDataAdapter("SELECT UyeID, Ad + ' ' + Soyad AS AdSoyad FROM Uyeler", bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "UyeID";     
            cmbUye.DataSource = dt;
        }

        private void KitaplariGetir()
        {
            SqlBaglantisi bgl = new SqlBaglantisi();
            SqlDataAdapter da = new SqlDataAdapter("SELECT KitapID, KitapAdi FROM Kitaplar", bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbKitap.DisplayMember = "KitapAdi";
            cmbKitap.ValueMember = "KitapID";         
            cmbKitap.DataSource = dt;
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null || cmbKitap.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir üye ve kitap seçtiğinizden emin olun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutOdunc = new SqlCommand("INSERT INTO OduncIslemleri (UyeID, KitapID, VerilisTarihi, TeslimEdilmesiGerekenTarih, IadeEdildiMi) Values (@p1, @p2, @p3, @p4, @p5)", bgl.baglanti());
                komutOdunc.Parameters.AddWithValue("@p1", cmbUye.SelectedValue);
                komutOdunc.Parameters.AddWithValue("@p2", cmbKitap.SelectedValue);
                komutOdunc.Parameters.AddWithValue("@p3", dtpVerilis.Value);
                komutOdunc.Parameters.AddWithValue("@p4", dtpTeslim.Value);
                komutOdunc.Parameters.AddWithValue("@p5", 0);
                komutOdunc.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla emanet verildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele();
            }
            catch(Exception hata)
            {
                MessageBox.Show("Ödünç verme işlemi sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            secilenIslemID = dataGridView1.Rows[secilen].Cells[0].Value.ToString();  
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (secilenIslemID == "")
            {
                MessageBox.Show("Lütfen iade alınacak işlemi tablodan seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult secim = MessageBox.Show("Bu kitabı teslim alındı olarak işaretlemek istiyor musunuz?", "İade Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (secim == DialogResult.Yes)
            {
                try
                {
                    SqlBaglantisi bgl = new SqlBaglantisi();
                    SqlCommand komutIade = new SqlCommand("UPDATE Oduncıslemleri SET IadeEdildiMi = 1 WHERE IslemID = @p1", bgl.baglanti());
                    komutIade.Parameters.AddWithValue("@p1", secilenIslemID);
                    komutIade.ExecuteNonQuery();

                    MessageBox.Show("Kitap başarıyla teslim alındı ve arşivlendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Listele();

                    secilenIslemID = "";
                }
                catch (Exception hata)
                {
                    MessageBox.Show("İade işlemi sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
