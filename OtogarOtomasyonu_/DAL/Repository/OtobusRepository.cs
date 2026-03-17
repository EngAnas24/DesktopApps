using DAL.IRepository;
using Entities;
using System.Data.SqlClient;

namespace DAL.Repository
{
        public class OtobusRepository : IOtobusRepository
        {
            private readonly string _cs;

            public OtobusRepository(string cs)
            {
                _cs = cs;
            }

            public List<Otobus> GetByFirma(int firmaId)
            {
                var list = new List<Otobus>();

                using (SqlConnection con = new SqlConnection(_cs))
                {
                    string q = @"SELECT OtobusId, Plaka, KoltukSayisi, FirmaId
                             FROM Otobusler WHERE FirmaId=@fid";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@fid", firmaId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Otobus
                        {
                            OtobusId = (int)dr["OtobusId"],
                            Plaka = dr["Plaka"].ToString(),
                            KoltukSayisi = (int)dr["KoltukSayisi"],
                            FirmaId = (int)dr["FirmaId"]
                        });
                    }
                }
                return list;
            }

            public void Ekle(Otobus o)
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    string q = @"INSERT INTO Otobusler(FirmaId, Plaka, KoltukSayisi)
                             VALUES(@fid,@plaka,@koltuk)";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@fid", o.FirmaId);
                    cmd.Parameters.AddWithValue("@plaka", o.Plaka);
                    cmd.Parameters.AddWithValue("@koltuk", o.KoltukSayisi);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public void Sil(int otobusId)
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    string q = "DELETE FROM Otobusler WHERE OtobusId=@id";
                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@id", otobusId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }


