using System.Data;
using System.Data.SqlClient;

namespace BLL.Hasta
{
    public class Hasta
    {
        string connectionString =
            "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=HastaneDb;Trusted_Connection=True;TrustServerCertificate=True";

        public void Ekle(string Ad, string Soyad, int Yas, string Cinsiyet, int MahalleId)
        {
            string query = @"INSERT INTO Hasta (Ad, Soyad, Yas, Cinsiyet, MahalleId)
                             VALUES (@Ad, @Soyad, @Yas, @Cinsiyet, @MahalleId)";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Ad", SqlDbType.NVarChar).Value = Ad;
                cmd.Parameters.Add("@Soyad", SqlDbType.NVarChar).Value = Soyad;
                cmd.Parameters.Add("@Yas", SqlDbType.Int).Value = Yas;
                cmd.Parameters.Add("@Cinsiyet", SqlDbType.NVarChar).Value = Cinsiyet;
                cmd.Parameters.Add("@MahalleId", SqlDbType.Int).Value = MahalleId;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Guncelle(int id, string ad, string soyad, int yas, string cinsiyet, int MahalleId)
        {
            string query = @"UPDATE Hasta
                             SET Ad=@Ad,
                                 Soyad=@Soyad,
                                 Yas=@Yas,
                                 Cinsiyet=@Cinsiyet,
                                 MahalleId=@MahalleId
                             WHERE Id=@Id";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Ad", SqlDbType.NVarChar).Value = ad;
                cmd.Parameters.Add("@Soyad", SqlDbType.NVarChar).Value = soyad;
                cmd.Parameters.Add("@Yas", SqlDbType.Int).Value = yas;
                cmd.Parameters.Add("@Cinsiyet", SqlDbType.NVarChar).Value = cinsiyet;
                cmd.Parameters.Add("@MahalleId", SqlDbType.Int).Value = MahalleId;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            string query = "DELETE FROM Hasta WHERE Id=@Id";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAll()
        {
            string query = @"SELECT 
                                h.Id,
                                h.Ad,
                                h.Soyad,
                                h.Yas,
                                h.Cinsiyet,
                                h.MahalleId,
                                m.Adi AS MahalleAdi
                             FROM Hasta h
                             INNER JOIN Mahalle m ON h.MahalleId = m.ID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
