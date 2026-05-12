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

namespace TeknikServisOtomasyonu
{
    public partial class FrmAnaMenu : Form
    {
        
        public FrmAnaMenu()
        {
            InitializeComponent();
        }
        SqlBaglantisi bgl = new SqlBaglantisi();
        private void button1_Click(object sender, EventArgs e)
        {
            FrmMusteriler frm = new FrmMusteriler();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmServis frm = new FrmServis();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmOdeme frm = new FrmOdeme();
            frm.Show();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }

       
        void IstatistikleriGetir()
        {
            try
            {
               
                SqlCommand cmd1 = new SqlCommand("SELECT SUM(OdenenTutar) FROM Odemeler", bgl.baglan());
                object kasaSonuc = cmd1.ExecuteScalar();
                lblKasa.Text = (kasaSonuc != DBNull.Value) ? kasaSonuc.ToString() + " ₺" : "0 ₺";

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM ServisKayitlari WHERE ServisDurumu != 'Teslim Edildi'", bgl.baglan());
                lblBekleyen.Text = cmd2.ExecuteScalar().ToString() + " Adet";

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Odemeler", bgl.baglan());
                lblTamamlanan.Text = cmd3.ExecuteScalar().ToString() + " Adet";
            }
            catch (Exception hata)
            {
                MessageBox.Show("İstatistikler yüklenirken bir sorun oluştu: " + hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
