using BLL.Services;
using DAL.Repository;
using Entities;
using System;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms;

namespace OtobusOtomasyonu_
{
        public partial class KayitOlFormu : Form
        {
        private readonly KullaniciService _service;


        public KayitOlFormu()
            {
                InitializeComponent();

                var repo = new KullaniciRepository(@"Server=DESKTOP-SPO32LR\SQLEXPRESS;Database=OtogarOtomasyonuDB;Trusted_Connection=True;");
                _service = new KullaniciService(repo);
            }

            private void btnKayitOl_Click(object sender, EventArgs e)
            {
                Kullanici k = new Kullanici
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                    Sifre = txtSifre.Text.Trim(),
                    Telefon = txtbTelephonNo.Text.Trim()
                };

                string sonuc = _service.KayitOl(k, txtSifreTekrar.Text.Trim());
                MessageBox.Show(sonuc);

                if (sonuc.StartsWith("Kayıt başarılı"))
                    this.Close();
            }

/*            private void lnklbGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            {
                KullanciGirisFormu kullanciGiris = new KullanciGirisFormu(service);
                kullanciGiris.ShowDialog();
            }*/
        }
    }



