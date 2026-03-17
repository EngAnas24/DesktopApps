using DAL.IRepository;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace DAL.Repository
{
    public class KullaniciRepository : IKullaniciRepository
    {
        private readonly string _connectionString;

        public KullaniciRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool KullaniciAdiVarMi(string kullaniciAdi)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kadi";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void KayitOl(Kullanici kullanici)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                string insertQuery = @"INSERT INTO Kullanicilar
                                       (AdSoyad, KullaniciAdi, Sifre, Telefon)
                                       VALUES (@ad, @kadi, @sifre, @telefon)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@ad", kullanici.AdSoyad);
                cmd.Parameters.AddWithValue("@kadi", kullanici.KullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", kullanici.Sifre);
                cmd.Parameters.AddWithValue("@telefon", kullanici.Telefon);

                cmd.ExecuteNonQuery();
            }
        }


        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT KullaniciId, AdSoyad 
                                 FROM Kullanicilar 
                                 WHERE KullaniciAdi=@kadi AND Sifre=@sifre";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Kullanici
                    {
                        KullaniciId = Convert.ToInt32(dr["KullaniciId"]),
                        AdSoyad = dr["AdSoyad"].ToString(),
                        KullaniciAdi = kullaniciAdi,
                        Sifre = sifre
                    };
                }

                return null;
            }

        }

    }
}