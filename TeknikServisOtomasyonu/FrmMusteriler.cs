using System;
using System.Data; 
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServisOtomasyonu
{
    public partial class FrmMusteriler : Form
    {
        public FrmMusteriler()
        {
            InitializeComponent();
        }


        SqlBaglantisi bgl = new SqlBaglantisi();
        string secilenId = "";

        private void FrmMusteriler_Load(object sender, EventArgs e)
        {

            Listele();
        }


        void Listele()
        {

            SqlDataAdapter da = new SqlDataAdapter("Select * From Musteriler", bgl.baglan());


            DataTable dt = new DataTable();


            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
        
            private void btnEkle_Click(object sender, EventArgs e)
        {
            
            SqlCommand komut = new SqlCommand("insert into Musteriler (Ad, Soyad, Telefon, Email, Adres, KayitTarihi) values (@p1, @p2, @p3, @p4, @p5, @p6)", bgl.baglan());

            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", txtTelefon.Text);
            komut.Parameters.AddWithValue("@p4", txtEmail.Text);
            komut.Parameters.AddWithValue("@p5", txtAdres.Text);
            komut.Parameters.AddWithValue("@p6", DateTime.Now); 

            komut.ExecuteNonQuery();

            MessageBox.Show("Müşteri sisteme başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele(); 
        
            }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            secilenId = dataGridView1.Rows[secilen].Cells[0].Value.ToString(); 
            txtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtEmail.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtAdres.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            SqlCommand komut = new SqlCommand("Delete From Musteriler where MusteriID=@p1", bgl.baglan());
            komut.Parameters.AddWithValue("@p1", secilenId);
            komut.ExecuteNonQuery();

            MessageBox.Show("Müşteri kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Listele(); 
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            
            SqlCommand komut = new SqlCommand("Update Musteriler set Ad=@p1, Soyad=@p2, Telefon=@p3, Email=@p4, Adres=@p5 where MusteriID=@p6", bgl.baglan());

            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", txtTelefon.Text);
            komut.Parameters.AddWithValue("@p4", txtEmail.Text);
            komut.Parameters.AddWithValue("@p5", txtAdres.Text);
            komut.Parameters.AddWithValue("@p6", secilenId); 

            komut.ExecuteNonQuery();

            MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele(); 
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlCommand komut = new SqlCommand("Select * From Musteriler Where Ad Like @aranan OR Soyad Like @aranan OR Telefon Like @aranan", bgl.baglan());
            komut.Parameters.AddWithValue("@aranan", "%" + txtAra.Text + "%");

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}