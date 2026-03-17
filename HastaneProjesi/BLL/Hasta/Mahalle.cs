using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Hasta
{
    public class Mahalle
    {
        string connectionString =
           "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=HastaneDb;Trusted_Connection=True;TrustServerCertificate=True";
        public DataTable GetAllMahalleler()
        {
            string query = "SELECT * FROM Mahalle";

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
