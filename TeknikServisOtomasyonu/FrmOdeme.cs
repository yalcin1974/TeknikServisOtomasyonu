using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServisOtomasyonu
{
    public partial class FrmOdeme : Form
    {
        public FrmOdeme()
        {
            InitializeComponent();
        }

        
        SqlBaglantisi bgl = new SqlBaglantisi();

        private void FrmOdeme_Load(object sender, EventArgs e)
        {
            Listele();
        }

       
        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT S.ServisID, C.Marka, C.Model, S.ArizaAciklama, S.ServisDurumu FROM ServisKayitlari S INNER JOIN Cihazlar C ON S.CihazID = C.CihazID WHERE S.ServisDurumu = 'Tamamlandı'", bgl.baglan());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtServisID.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (txtServisID.Text == "")
            {
                MessageBox.Show("Lütfen önce tablodan cihaz seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
            
                SqlCommand cmdKontrol = new SqlCommand("SELECT COUNT(*) FROM Ucretlendirme WHERE ServisID=@id", bgl.baglan());
                cmdKontrol.Parameters.AddWithValue("@id", txtServisID.Text);

                if (Convert.ToInt32(cmdKontrol.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Bu cihazın faturası zaten kesilmiş!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                
                SqlCommand cmdTarih = new SqlCommand("SELECT KabulTarihi FROM ServisKayitlari WHERE ServisID=@id", bgl.baglan());
                cmdTarih.Parameters.AddWithValue("@id", txtServisID.Text);
                int gunFarki = (DateTime.Now - Convert.ToDateTime(cmdTarih.ExecuteScalar())).Days;

                
                decimal iscilik = txtIscilik.Text == "" ? 0 : Convert.ToDecimal(txtIscilik.Text);
                decimal parca = txtParca.Text == "" ? 0 : Convert.ToDecimal(txtParca.Text);

               
                string sorgu = @"
            INSERT INTO Ucretlendirme (ServisID, IscilikUcreti, ParcaUcreti) VALUES (@id, @iscilik, @parca);
            INSERT INTO Odemeler (ServisID, OdenenTutar, OdemeTipi, OdemeTarihi) VALUES (@id, @toplam, 'Nakit', GETDATE());
            UPDATE ServisKayitlari SET ServisDurumu='Teslim Edildi', TeslimTarihi=GETDATE() WHERE ServisID=@id;";

                SqlCommand komut = new SqlCommand(sorgu, bgl.baglan());
                komut.Parameters.AddWithValue("@id", txtServisID.Text);
                komut.Parameters.AddWithValue("@iscilik", iscilik);
                komut.Parameters.AddWithValue("@parca", parca);
                komut.Parameters.AddWithValue("@toplam", iscilik + parca);
                komut.ExecuteNonQuery();

                
                MessageBox.Show($"Ücreti nakit olarak ödendi.\nCihazın serviste kalma süresi: {gunFarki} gün.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtServisID.Clear();
                txtIscilik.Clear();
                txtParca.Clear();
                Listele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sistemsel bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }