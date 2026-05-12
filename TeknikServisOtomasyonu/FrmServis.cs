using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServisOtomasyonu
{
    public partial class FrmServis : Form
    {
        public FrmServis()
        {
            InitializeComponent();
        }

        SqlBaglantisi bgl = new SqlBaglantisi();

        private void FrmServis_Load(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()  
        {
          
            SqlDataAdapter da = new SqlDataAdapter("SELECT C.CihazID, C.MusteriID, C.Marka, C.Model, C.SeriNo, S.ArizaAciklama, S.ServisDurumu, S.KabulTarihi FROM Cihazlar C INNER JOIN ServisKayitlari S ON C.CihazID = S.CihazID", bgl.baglan());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut1 = new SqlCommand("insert into Cihazlar (MusteriID, Marka, Model, SeriNo) values (@p1, @p2, @p3, @p4); SELECT SCOPE_IDENTITY();", bgl.baglan());
                komut1.Parameters.AddWithValue("@p1", txtMusteriID.Text);
                komut1.Parameters.AddWithValue("@p2", txtMarka.Text);
                komut1.Parameters.AddWithValue("@p3", txtModel.Text);
                komut1.Parameters.AddWithValue("@p4", txtSeriNo.Text);

                
                int yeniCihazID = Convert.ToInt32(komut1.ExecuteScalar());

                
                SqlCommand komut2 = new SqlCommand("insert into ServisKayitlari (CihazID, KabulTarihi, ArizaAciklama, ServisDurumu, KullaniciID) values (@p5, @p6, @p7, @p8, @p9)", bgl.baglan());
                komut2.Parameters.AddWithValue("@p5", yeniCihazID);
                komut2.Parameters.AddWithValue("@p6", DateTime.Now);
                komut2.Parameters.AddWithValue("@p7", txtArizaAciklama.Text);
                komut2.Parameters.AddWithValue("@p8", cmbDurum.Text);
                komut2.Parameters.AddWithValue("@p9", 1); 

                komut2.ExecuteNonQuery();

                MessageBox.Show("Cihaz ve servis kaydı başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt oluşturulurken hata: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        string secilenCihazID = "";
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            secilenCihazID = dataGridView1.Rows[secilen].Cells[0].Value.ToString();

            
            txtMusteriID.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtMarka.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtModel.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtSeriNo.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtArizaAciklama.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            cmbDurum.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
               
                SqlCommand komut = new SqlCommand("Update ServisKayitlari set ArizaAciklama=@p1, ServisDurumu=@p2 where CihazID=@p3", bgl.baglan());
                komut.Parameters.AddWithValue("@p1", txtArizaAciklama.Text);
                komut.Parameters.AddWithValue("@p2", cmbDurum.Text);
                komut.Parameters.AddWithValue("@p3", secilenCihazID);
                komut.ExecuteNonQuery();

                MessageBox.Show("Servis durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Güncelleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
