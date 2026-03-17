using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class DestekFormu : Form
    {
        string baglanti = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        public DestekFormu()
        {
            InitializeComponent();
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtTc.Text) ||
                string.IsNullOrWhiteSpace(txtMesaj.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                string sql = @"INSERT INTO DestekMesajlari
                               (YolcuAdSoyad, Telefon, TcKimlikNo, Mesaj)
                               VALUES (@ad,@tel,@tc,@mesaj)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                cmd.Parameters.AddWithValue("@tel", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@tc", txtTc.Text);
                cmd.Parameters.AddWithValue("@mesaj", txtMesaj.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Mesajınız admin'e iletildi ");
            this.Close();
        }
    }
}
