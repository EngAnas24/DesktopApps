using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.IRepository;
using Entities;
using System.Data.SqlClient;
namespace DAL.Repository
{   
        public class AdminRepository : IAdminRepository
        {
            private readonly string _connectionString;

            public AdminRepository(string connectionString)
            {
                _connectionString = connectionString;
            }

            public Admin GetByLogin(string kullaniciAdi, string sifre)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = @"SELECT AdminId, KullaniciAdi, AdSoyad, Telefon, FirmaId
                                 FROM Adminler
                                 WHERE KullaniciAdi=@kadi AND Sifre=@sifre";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Admin
                            {
                                AdminId = (int)dr["AdminId"],
                                KullaniciAdi = dr["KullaniciAdi"].ToString(),
                                AdSoyad = dr["AdSoyad"].ToString(),
                                Telefon = dr["Telefon"].ToString(),
                                FirmaId = (int)dr["FirmaId"]
                            };
                        }
                    }
                }
                return null;
            }


        public bool KullaniciAdiVarMi(string kullaniciAdi)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string q = "SELECT COUNT(*) FROM Adminler WHERE KullaniciAdi=@kadi";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);

                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Ekle(Admin admin)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string q = @"INSERT INTO Adminler
                             (AdSoyad, KullaniciAdi, Sifre, FirmaId, Telefon)
                             VALUES (@ad,@kadi,@sifre,@fid,@tel)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@ad", admin.AdSoyad);
                cmd.Parameters.AddWithValue("@kadi", admin.KullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", admin.Sifre);
                cmd.Parameters.AddWithValue("@fid", admin.FirmaId);
                cmd.Parameters.AddWithValue("@tel", admin.Telefon);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
