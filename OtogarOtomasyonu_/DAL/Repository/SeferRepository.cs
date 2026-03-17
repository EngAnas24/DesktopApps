using DAL.IRepository;
using Entities;
using Entities.Dtos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DAL.Repository
{
    public class SeferRepository : ISeferRepository
    {
        private readonly string _cs;

        public SeferRepository(string connectionString)
        {
            _cs = connectionString;
        }

        public List<Sefer> GetByFirma(int firmaId)
        {
            var list = new List<Sefer>();

            using (SqlConnection con = new SqlConnection(_cs))
            {
                string q = @"
                    SELECT sf.SeferId, sf.GuzergahId, sf.OtobusId, sf.KalkisZamani, sf.Ucret
                    FROM Seferler sf
                    INNER JOIN Guzergahlar g ON sf.GuzergahId = g.GuzergahId
                    WHERE g.FirmaId = @fid";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@fid", firmaId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Sefer
                    {
                        SeferId = Convert.ToInt32(dr["SeferId"]),
                        GuzergahId = Convert.ToInt32(dr["GuzergahId"]),
                        OtobusId = Convert.ToInt32(dr["OtobusId"]),
                        KalkisZamani = Convert.ToDateTime(dr["KalkisZamani"]),
                        Ucret = Convert.ToDecimal(dr["Ucret"])
                    });
                }
            }

            return list;
        }

        public void Add(Sefer sefer)
        {
            using (var con = new SqlConnection(_cs))
            {
                string q = @"
                    INSERT INTO Seferler (GuzergahId, OtobusId, KalkisZamani, Ucret)
                    VALUES (@g, @o, @k, @u)";

                var cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@g", sefer.GuzergahId);
                cmd.Parameters.AddWithValue("@o", sefer.OtobusId);
                cmd.Parameters.AddWithValue("@k", sefer.KalkisZamani);
                cmd.Parameters.AddWithValue("@u", sefer.Ucret);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int seferId)
        {
            using (var con = new SqlConnection(_cs))
            {
                var cmd = new SqlCommand(
                    "DELETE FROM Seferler WHERE SeferId=@id", con);
                cmd.Parameters.AddWithValue("@id", seferId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<SeferAramaDto> Ara(int neredenId, int nereyeId, DateTime tarih)
        {
            var list = new List<SeferAramaDto>();

            using (var con = new SqlConnection(_cs))
            {
                string q = @"
                    SELECT s.SeferId,
                           sh1.SehirAdi AS Nereden,
                           sh2.SehirAdi AS Nereye,
                           s.KalkisZamani,
                           s.Ucret
                    FROM Seferler s
                    INNER JOIN Guzergahlar g ON s.GuzergahId = g.GuzergahId
                    INNER JOIN Sehirler sh1 ON g.CikisSehirId = sh1.SehirId
                    INNER JOIN Sehirler sh2 ON g.VarisSehirId = sh2.SehirId
                    WHERE g.CikisSehirId = @n1
                      AND g.VarisSehirId = @n2
                      AND CAST(s.KalkisZamani AS DATE) = @t";

                var cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@n1", neredenId);
                cmd.Parameters.AddWithValue("@n2", nereyeId);
                cmd.Parameters.AddWithValue("@t", tarih.Date);

                con.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new SeferAramaDto
                    {
                        SeferId = Convert.ToInt32(dr["SeferId"]),
                        Nereden = dr["Nereden"].ToString(),
                        Nereye = dr["Nereye"].ToString(),
                        KalkisZamani = Convert.ToDateTime(dr["KalkisZamani"]),
                        Ucret = Convert.ToDecimal(dr["Ucret"])
                    });
                }
            }

            return list;
        }
    }
}
