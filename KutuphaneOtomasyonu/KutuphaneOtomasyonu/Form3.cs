using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form3 : Form
    {
        string secilenID = "";
        public Form3()
        {
            InitializeComponent();    
        }

        private void Listele()
        {
            SqlBaglantisi bgl = new SqlBaglantisi();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Kitaplar", bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                MessageBox.Show("Lütfen en azından Kitap Adı ve Yazar alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komut = new SqlCommand("INSERT INTO Kitaplar (KitapAdi, Yazar, Yayinevi, SayfaSayisi) VALUES (@p1, @p2, @p3, @p4)", bgl.baglanti());

                komut.Parameters.AddWithValue("@p1", txtKitapAdi.Text);
                komut.Parameters.AddWithValue("@p2", txtYazar.Text);
                komut.Parameters.AddWithValue("@p3", txtYayinevi.Text);
                komut.Parameters.AddWithValue("@p4", txtSayfa.Text);
                komut.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla sisteme eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtKitapAdi.Text = "";
                txtYazar.Text = "";
                txtYayinevi.Text = "";
                txtSayfa.Text = "";
                txtKitapAdi.Focus();
                Listele();
            }

            catch (Exception hata)
            {
                MessageBox.Show("Kitap eklenirken bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         }

        private void Form3_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            secilenID = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtKitapAdi.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtYazar.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtYayinevi.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtSayfa.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenID == "")
            {
                MessageBox.Show("Lütfen önce tablodan silmek istediğiniz kitabı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult secim = MessageBox.Show("Bu kitabı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                try
                {
                    SqlBaglantisi bgl = new SqlBaglantisi();
                    SqlCommand komutSil = new SqlCommand("DELETE FROM Kitaplar WHERE KitapID=@p1", bgl.baglanti());
                    komutSil.Parameters.AddWithValue("@p1", secilenID);
                    komutSil.ExecuteNonQuery();
                    MessageBox.Show("Kitap başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Listele();

                    txtKitapAdi.Text = "";
                    txtYazar.Text = "";
                    txtYayinevi.Text = "";
                    txtSayfa.Text = "";
                    secilenID = "";

                }
                catch(Exception hata)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenID == "" || string.IsNullOrWhiteSpace(txtKitapAdi.Text))
            {
                MessageBox.Show("Lütfen güncellenecek kitabı seçin ve bilgilerin boş olmadığından emin olun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutGuncelle = new SqlCommand("UPDATE Kitaplar SET KitapAdi=@p1, Yazar=@p2, Yayinevi=@p3, SayfaSayisi=@p4 WHERE KitapID=@p5", bgl.baglanti());

                komutGuncelle.Parameters.AddWithValue("@p1", txtKitapAdi.Text);
                komutGuncelle.Parameters.AddWithValue("@p2", txtYazar.Text);
                komutGuncelle.Parameters.AddWithValue("@p3", txtYayinevi.Text);
                komutGuncelle.Parameters.AddWithValue("@p4", txtSayfa.Text);
                komutGuncelle.Parameters.AddWithValue("@p5", secilenID);

                komutGuncelle.ExecuteNonQuery();

                MessageBox.Show("Kitap bilgileri başarıyla güncellendi!", "Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele();
                txtKitapAdi.Text = "";
                txtYazar.Text = "";
                txtYayinevi.Text = "";
                txtSayfa.Text = "";
                secilenID = "";

            }
            catch(Exception hata)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
