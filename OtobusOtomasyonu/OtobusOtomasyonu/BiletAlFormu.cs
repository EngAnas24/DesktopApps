using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtobusOtomasyonu
{
    public partial class BiletAlFormu : Form
    {
        string baglanti =
            "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        int seciliSeferId = -1;
        int seciliKoltukNo = -1;
        int koltukSayisi = 0;

        public BiletAlFormu()
        {
            InitializeComponent();
        }

        private void BiletAlFormu_Load(object sender, EventArgs e)
        {
            SehirleriYukle();
            dtpTarih.Value = DateTime.Today;
            dtpTarih.MinDate = DateTime.Today;
        }

        
        private void SehirleriYukle()
        {
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbNereden.DataSource = dt.Copy();
                cmbNereden.DisplayMember = "SehirAdi";
                cmbNereden.ValueMember = "SehirId";

                cmbNereye.DataSource = dt;
                cmbNereye.DisplayMember = "SehirAdi";
                cmbNereye.ValueMember = "SehirId";
            }

            cmbNereden.SelectedIndex = -1;
            cmbNereye.SelectedIndex = -1;
        }

        
        private void btnAra_Click(object sender, EventArgs e)
        {
            if (cmbNereden.SelectedIndex == -1 || cmbNereye.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen şehirleri seçiniz.");
                return;
            }

            int neredenId = Convert.ToInt32(cmbNereden.SelectedValue);
            int nereyeId = Convert.ToInt32(cmbNereye.SelectedValue);
            DateTime tarih = dtpTarih.Value.Date;

            SeferleriYukle(neredenId, nereyeId, tarih);
        }

        
        private void SeferleriYukle(int neredenId, int nereyeId, DateTime tarih)
        {
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                string sql = @"
                SELECT s.SeferId,
                       CONCAT(c1.SehirAdi, ' → ', c2.SehirAdi,
                              ' | ', FORMAT(s.KalkisZamani,'dd.MM.yyyy HH:mm'),
                              ' | ', s.Ucret, ' TL') AS SeferBilgi,
                       o.KoltukSayisi
                FROM Seferler s
                INNER JOIN Guzergahlar g ON s.GuzergahId = g.GuzergahId
                INNER JOIN Sehirler c1 ON g.CikisSehirId = c1.SehirId
                INNER JOIN Sehirler c2 ON g.VarisSehirId = c2.SehirId
                INNER JOIN Otobusler o ON s.OtobusId = o.OtobusId
                WHERE g.CikisSehirId = @n1
                  AND g.VarisSehirId = @n2
                  AND CAST(s.KalkisZamani AS DATE) = @t";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n1", neredenId);
                cmd.Parameters.AddWithValue("@n2", nereyeId);
                cmd.Parameters.AddWithValue("@t", tarih);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSeferler.DataSource = dt;
                cmbSeferler.DisplayMember = "SeferBilgi";
                cmbSeferler.ValueMember = "SeferId";
                cmbSeferler.SelectedIndex = -1;

                flpKoltuklar.Controls.Clear();
            }
        }

        
        private void cmbSeferler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSeferler.SelectedIndex == -1) return;

            DataRowView drv = cmbSeferler.SelectedItem as DataRowView;
            seciliSeferId = Convert.ToInt32(drv["SeferId"]);
            koltukSayisi = Convert.ToInt32(drv["KoltukSayisi"]);

            KoltuklariCiz();
        }

     
        private void KoltuklariCiz()
        {
            flpKoltuklar.Controls.Clear();
            seciliKoltukNo = -1;

            bool[] doluKoltuklar = DoluKoltuklariGetir();

            for (int i = 1; i <= koltukSayisi; i++)
            {
                Button btn = new Button();
                btn.Width = 45;
                btn.Height = 40;
                btn.Text = i.ToString();
                btn.Tag = i;

                if (doluKoltuklar[i])
                {
                    btn.BackColor = Color.Red;
                    btn.Enabled = false;
                }
                else
                {
                    btn.BackColor = Color.LightGreen;
                    btn.Click += Koltuk_Click;
                }

                flpKoltuklar.Controls.Add(btn);
            }
        }

        
        private bool[] DoluKoltuklariGetir()
        {
            bool[] dolu = new bool[koltukSayisi + 1];

            using (SqlConnection con = new SqlConnection(baglanti))
            {
                string sql = "SELECT KoltukNo FROM Biletler WHERE SeferId=@sid";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@sid", seciliSeferId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int no = Convert.ToInt32(dr["KoltukNo"]);
                    if (no <= koltukSayisi)
                        dolu[no] = true;
                }
            }
            return dolu;
        }

     
        private void Koltuk_Click(object sender, EventArgs e)
        {
            foreach (Control c in flpKoltuklar.Controls)
            {
                if (c is Button b && b.Enabled)
                    b.BackColor = Color.LightGreen;
            }

            Button btn = sender as Button;
            btn.BackColor = Color.Orange;
            seciliKoltukNo = Convert.ToInt32(btn.Tag);
        }

        
        private void btnBiletAl_Click(object sender, EventArgs e)
        {
            if (seciliSeferId == -1 || seciliKoltukNo == -1)
            {
                MessageBox.Show("Lütfen sefer ve koltuk seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtTc.Text))
            {
                MessageBox.Show("Yolcu bilgilerini giriniz.");
                return;
            }

            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();

                int yolcuId = -1;
                string sqlYolcu =
                    "SELECT YolcuId FROM Yolcular WHERE TcKimlikNo=@tc";
                SqlCommand cmdYolcu = new SqlCommand(sqlYolcu, con);
                cmdYolcu.Parameters.AddWithValue("@tc", txtTc.Text);

                object res = cmdYolcu.ExecuteScalar();
                if (res != null)
                {
                    yolcuId = Convert.ToInt32(res);
                }
                else
                {
                    string insertYolcu = @"
                    INSERT INTO Yolcular(AdSoyad, Telefon, TcKimlikNo)
                    OUTPUT INSERTED.YolcuId
                    VALUES(@ad,@tel,@tc)";
                    SqlCommand cmdIns = new SqlCommand(insertYolcu, con);
                    cmdIns.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    cmdIns.Parameters.AddWithValue("@tel", txtTelefon.Text);
                    cmdIns.Parameters.AddWithValue("@tc", txtTc.Text);

                    yolcuId = Convert.ToInt32(cmdIns.ExecuteScalar());
                }

                string insertBilet = @"
                INSERT INTO Biletler(SeferId, YolcuId, KoltukNo, RezervasyonTarihi)
                VALUES(@sid,@yid,@koltuk,GETDATE())";

                SqlCommand cmdBilet = new SqlCommand(insertBilet, con);
                cmdBilet.Parameters.AddWithValue("@sid", seciliSeferId);
                cmdBilet.Parameters.AddWithValue("@yid", yolcuId);
                cmdBilet.Parameters.AddWithValue("@koltuk", seciliKoltukNo);

                cmdBilet.ExecuteNonQuery();
            }

            MessageBox.Show("Bilet başarıyla alındı");
            KoltuklariCiz();
        }

    }
}
