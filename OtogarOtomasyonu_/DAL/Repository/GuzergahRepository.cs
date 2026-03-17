using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DAL.IRepository;
using Entities;

namespace DAL.Repository
{
    public class GuzergahRepository : IGuzergahRepository
    {
        private readonly string _cs;

        public GuzergahRepository(string cs)
        {
            _cs = cs;
        }

        public List<Guzergah> GetByFirma(int firmaId)
        {
            var list = new List<Guzergah>();

            using (SqlConnection con = new SqlConnection(_cs))
            {
                con.Open();
                string q = @"SELECT g.GuzergahId,
                                    g.CikisSehirId,
                                    g.VarisSehirId,
                                    s1.SehirAdi AS Nereden,
                                    s2.SehirAdi AS Nereye,
                                    g.MesafeKm
                             FROM Guzergahlar g
                             JOIN Sehirler s1 ON g.CikisSehirId = s1.SehirId
                             JOIN Sehirler s2 ON g.VarisSehirId = s2.SehirId
                             WHERE g.FirmaId=@sid";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@sid", firmaId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new Guzergah
                            {
                                GuzergahId = (int)dr["GuzergahId"],
                                Nereden = dr["Nereden"].ToString(),
                                Nereye = dr["Nereye"].ToString(),
                                MesafeKm = Convert.ToDecimal(dr["MesafeKm"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public void Add(Guzergah g)
        {
            using (SqlConnection con = new SqlConnection(_cs))
            {
                con.Open();
                string q = @"INSERT INTO Guzergahlar
                             (FirmaId, CikisSehirId, VarisSehirId, MesafeKm)
                             VALUES (@f, @c, @v, @m)";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@f", g.FirmaId);
                    cmd.Parameters.AddWithValue("@c", g.CikisSehirId);
                    cmd.Parameters.AddWithValue("@v", g.VarisSehirId);
                    cmd.Parameters.AddWithValue("@m", g.MesafeKm);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Guzergahlar WHERE GuzergahId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Guzergah g, int id)
        {
            using (SqlConnection con = new SqlConnection(_cs))
            {
                con.Open();
                string q = @"UPDATE Guzergahlar
                             SET CikisSehirId = @n1,
                                 VarisSehirId = @n2,
                                 MesafeKm = @km
                             WHERE GuzergahId = @id";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@n1", g.CikisSehirId);
                    cmd.Parameters.AddWithValue("@n2", g.VarisSehirId);
                    cmd.Parameters.AddWithValue("@km", g.MesafeKm);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
