using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu
{
    public partial class Form4 : Form
    {
        string secilenID = "";
        private void Listele()
        {
            SqlBaglantisi bgl = new SqlBaglantisi();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Uyeler", bgl.baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen en azından Ad ve Soyad alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();
                SqlCommand komutEkle = new SqlCommand("INSERT INTO Uyeler (Ad, Soyad, Telefon, TCno, Sifre) VALUES (@p1, @p2, @p3, @p4, @p5)", bgl.baglanti());

                komutEkle.Parameters.AddWithValue("@p1", txtAd.Text);
                komutEkle.Parameters.AddWithValue("@p2", txtSoyad.Text);
                komutEkle.Parameters.AddWithValue("@p3", txtTelefon.Text);
                komutEkle.Parameters.AddWithValue("@p4", txtTc.Text);
                komutEkle.Parameters.AddWithValue("@p5", txtSifre.Text);
                komutEkle.ExecuteNonQuery();

                MessageBox.Show("Yeni üye başarıyla sisteme eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele();
                txtAd.Text = "";
                txtSoyad.Text = "";
                txtTelefon.Text = "";
                txtTc.Text = "";
                txtSifre.Text = "";
                txtAd.Focus();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Üye eklenirken bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            secilenID = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtTc.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenID == "")
            {
                MessageBox.Show("Lütfen önce listeden silinecek üyeyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult secim = MessageBox.Show("Bu üyeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                try
                {
                    SqlBaglantisi bgl = new SqlBaglantisi();
                    SqlCommand komutSil = new SqlCommand("DELETE FROM Uyeler WHERE UyeID = @p1", bgl.baglanti());
                    komutSil.Parameters.AddWithValue("@p1", secilenID);
                    komutSil.ExecuteNonQuery();

                    MessageBox.Show("Üye başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Listele();

                    txtAd.Text = "";
                    txtSoyad.Text = "";
                    txtTelefon.Text = "";
                    txtTc.Text = "";
                }
                catch(Exception hata)
                {
                    MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTc.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen güncellenecek üyenin tüm bilgilerini eksiksiz doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlBaglantisi bgl = new SqlBaglantisi();

                SqlCommand komutGuncelle = new SqlCommand("UPDATE Uyeler SET Ad=@p1, Soyad=@p2, Telefon=@p3, Sifre=@p4 WHERE TCNo=@p5", bgl.baglanti());

                komutGuncelle.Parameters.AddWithValue("@p1", txtAd.Text);
                komutGuncelle.Parameters.AddWithValue("@p2", txtSoyad.Text);
                komutGuncelle.Parameters.AddWithValue("@p3", txtTelefon.Text);
                komutGuncelle.Parameters.AddWithValue("@p4", txtSifre.Text);
                komutGuncelle.Parameters.AddWithValue("@p5", txtTc.Text);

                komutGuncelle.ExecuteNonQuery();

                MessageBox.Show("Üye bilgileri başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele(); 

                txtAd.Clear(); 
                txtSoyad.Clear(); 
                txtTc.Clear(); 
                txtTelefon.Clear(); 
                txtSifre.Clear();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Üye güncellenirken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
