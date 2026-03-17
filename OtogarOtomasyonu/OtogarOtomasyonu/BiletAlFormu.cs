using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace OtobusOtomasyonu
{
    public partial class BiletAlFormu : XtraForm
    {
        // يفضل وضع سلسلة الاتصال في ملف Config، لكن سنبقيها هنا كما طلبت مع تحسينها
        private readonly string baglanti = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;";

        private int seciliSeferId = -1;
        private int seciliKoltukNo = -1;
        private int koltukSayisi = 0;

        public BiletAlFormu()
        {
            InitializeComponent();
        }

        private void BiletAlFormu_Load_1(object sender, EventArgs e)
        {
            SehirleriYukle();
            dtpTarih.EditValue = DateTime.Today;
            dtpTarih.Properties.MinValue = DateTime.Today; // منع اختيار تاريخ قديم
        }

        private void SehirleriYukle()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SehirId, SehirAdi FROM Sehirler", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // إعداد الـ ComboBoxes
                    SetupLookUp(cmbNereden, dt.Copy(), "SehirAdi", "SehirId");
                    SetupLookUp(cmbNereye, dt, "SehirAdi", "SehirId");
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Şehirler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        // دالة مساعدة لتقليل تكرار الكود
        private void SetupLookUp(LookUpEdit lookup, DataTable dt, string display, string value)
        {
            lookup.Properties.DataSource = dt;
            lookup.Properties.DisplayMember = display;
            lookup.Properties.ValueMember = value;
            lookup.EditValue = null;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (cmbNereden.EditValue == null || cmbNereye.EditValue == null || dtpTarih.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen tüm alanları (Nereden, Nereye, Tarih) doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int neredenId = Convert.ToInt32(cmbNereden.EditValue);
            int nereyeId = Convert.ToInt32(cmbNereye.EditValue);
            DateTime tarih = Convert.ToDateTime(dtpTarih.EditValue).Date;

            SeferleriYukle(neredenId, nereyeId, tarih);
        }

        private void SeferleriYukle(int neredenId, int nereyeId, DateTime tarih)
        {
            try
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
                    cmd.Parameters.Add("@t", SqlDbType.Date).Value = tarih;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSeferler.Properties.DataSource = dt;
                    cmbSeferler.Properties.DisplayMember = "SeferBilgi";
                    cmbSeferler.Properties.ValueMember = "SeferId";
                    cmbSeferler.EditValue = null; // إعادة تعيين الاختيار عند البحث الجديد

                    if (dt.Rows.Count == 0)
                    {
                        pnlKoltuklar.Controls.Clear();
                        XtraMessageBox.Show("Aradığınız kriterlere uygun sefer bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Seferler getirilirken hata: " + ex.Message);
            }
        }

        private void cmbSeferler_EditValueChanged(object sender, EventArgs e)
        {
            if (cmbSeferler.EditValue == null)
            {
                seciliSeferId = -1;
                return;
            }

            var row = cmbSeferler.Properties.GetDataSourceRowByKeyValue(cmbSeferler.EditValue) as DataRowView;
            if (row != null)
            {
                seciliSeferId = Convert.ToInt32(row["SeferId"]);
                koltukSayisi = Convert.ToInt32(row["KoltukSayisi"]);
                KoltuklariCiz();
            }
        }

        private void KoltuklariCiz()
        {
            pnlKoltuklar.Controls.Clear();
            pnlKoltuklar.SuspendLayout();

            seciliKoltukNo = -1;
            bool[] doluKoltuklar = DoluKoltuklariGetir();

            int xBaslangic = 20; 
            int yBaslangic = 20; 
            int x = xBaslangic;
            int y = yBaslangic;
            int koltukGenislik = 45;
            int koltukYukseklik = 40;
            int mesafe = 10; // المسافة بين الكراسي

            for (int i = 1; i <= koltukSayisi; i++)
            {
                SimpleButton btn = new SimpleButton();
                btn.Size = new Size(koltukGenislik, koltukYukseklik);
                btn.Text = i.ToString();
                btn.Tag = i;
                btn.Location = new Point(x, y);

                // تنسيق الألوان
                if (i < doluKoltuklar.Length && doluKoltuklar[i])
                {
                    btn.Appearance.BackColor = Color.Crimson;
                    btn.Enabled = false;
                }
                else
                {
                    btn.Appearance.BackColor = Color.MediumSeaGreen;
                    btn.Click += Koltuk_Click;
                }

                pnlKoltuklar.Controls.Add(btn);

                // ترتيب الكراسي (بفرض أن الباص 4 مقاعد في الصف)
                if (i % 4 == 0) // بعد كل 4 كراسي، انزل سطر جديد
                {
                    x = xBaslangic;
                    y += koltukYukseklik + mesafe;
                }
                else
                {
                    x += koltukGenislik + mesafe;

                    // إضافة ممر في المنتصف (بعد الكرسي الثاني في كل صف)
                    if (i % 4 == 2)
                    {
                        x += 30; // مساحة الممر
                    }
                }
            }

            pnlKoltuklar.ResumeLayout();
        }
        private bool[] DoluKoltuklariGetir()
        {
            bool[] dolu = new bool[koltukSayisi + 1];
            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    string sql = "SELECT KoltukNo FROM Biletler WHERE SeferId=@sid";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@sid", seciliSeferId);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int no = Convert.ToInt32(dr["KoltukNo"]);
                            if (no <= koltukSayisi) dolu[no] = true;
                        }
                    }
                }
            }
            catch (Exception ex) { XtraMessageBox.Show("Koltuk bilgisi alınamadı: " + ex.Message); }
            return dolu;
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            foreach (Control c in pnlKoltuklar.Controls)
            {
                if (c is SimpleButton b && b.Enabled)
                    b.Appearance.BackColor = Color.MediumSeaGreen;
            }

            if (sender is SimpleButton btn)
            {
                btn.Appearance.BackColor = Color.Orange;
                seciliKoltukNo = Convert.ToInt32(btn.Tag);
            }
        }

        private void btnBiletAl_Click(object sender, EventArgs e)
        {
            if (seciliSeferId == -1 || seciliKoltukNo == -1)
            {
                XtraMessageBox.Show("Lütfen bir sefer ve boş bir koltuk seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTc.Text))
            {
                XtraMessageBox.Show("Lütfen yolcu adını و TC Kimlik numarasını giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(baglanti))
                {
                    con.Open();
                    // استخدام Transaction لضمان سلامة البيانات
                    SqlTransaction tran = con.BeginTransaction();

                    try
                    {
                        // 1. التعامل مع Yolcu
                        int yolcuId;
                        SqlCommand cmdYolcu = new SqlCommand("SELECT YolcuId FROM Yolcular WHERE TcKimlikNo=@tc", con, tran);
                        cmdYolcu.Parameters.AddWithValue("@tc", txtTc.Text.Trim());

                        object res = cmdYolcu.ExecuteScalar();
                        if (res != null)
                        {
                            yolcuId = Convert.ToInt32(res);
                        }
                        else
                        {
                            string insertYolcu = "INSERT INTO Yolcular(AdSoyad, Telefon, TcKimlikNo) OUTPUT INSERTED.YolcuId VALUES(@ad,@tel,@tc)";
                            SqlCommand cmdIns = new SqlCommand(insertYolcu, con, tran);
                            cmdIns.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                            cmdIns.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                            cmdIns.Parameters.AddWithValue("@tc", txtTc.Text.Trim());
                            yolcuId = Convert.ToInt32(cmdIns.ExecuteScalar());
                        }

                        // 2. حجز التذكرة
                        string insertBilet = "INSERT INTO Biletler(SeferId, YolcuId, KoltukNo, RezervasyonTarihi) VALUES(@sid,@yid,@koltuk,GETDATE())";
                        SqlCommand cmdBilet = new SqlCommand(insertBilet, con, tran);
                        cmdBilet.Parameters.AddWithValue("@sid", seciliSeferId);
                        cmdBilet.Parameters.AddWithValue("@yid", yolcuId);
                        cmdBilet.Parameters.AddWithValue("@koltuk", seciliKoltukNo);
                        cmdBilet.ExecuteNonQuery();

                        tran.Commit();
                        XtraMessageBox.Show("Bilet başarıyla alındı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        KoltuklariCiz();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İşlem sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void Close_Click(object sender, EventArgs e) => this.Close();
    }
}