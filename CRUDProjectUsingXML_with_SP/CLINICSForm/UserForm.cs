using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CLINICSForm
{
    public partial class UserForm : Form
    {
        public static class DbHelper
        {
            private static string ConnectionString =
                "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=AnasCompany;Trusted_Connection=true;TrustServerCertificate=True";

            public static DataTable ExecuteSpSql(SpSql sp)
            {
                DataTable stage1 = new DataTable();

                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sp.Sql, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@XmlParam",
                        string.IsNullOrEmpty(sp.XmlParam) ? "<ROW/>" : sp.XmlParam);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(stage1);
                }

                if (stage1.Rows.Count == 0)
                    throw new Exception("Query did not return SQL");

                string realSql = stage1.Rows[0]["SqlText"].ToString();

                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(realSql, con))
                {
                    DataTable finalTable = new DataTable();
                    da.Fill(finalTable);
                    return finalTable;
                }
            }
        }

        public class SelectBase
        {
            private readonly string _connStr = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=AnasCompany;Trusted_Connection=true;TrustServerCertificate=True";

            public SpSql GetSql(string QueryName)
            {
                using (SqlConnection con = new SqlConnection(_connStr))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT SqlBase, SqlText
                        FROM SYS_SQL_QUERIES
                        WHERE QueryName = @QueryName", con);

                    cmd.Parameters.AddWithValue("@QueryName", QueryName);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (!dr.Read())
                        throw new Exception("Query not found : " + QueryName);

                    return new SpSql
                    {
                        SqlBase = dr["SqlBase"].ToString(),
                        Sql = dr["SqlText"].ToString()
                    };
                }
            }
        }

        public class SpSql
        {
            public string SqlBase { get; set; }
            public string Sql { get; set; }
            public string XmlParam { get; set; }
        }

        class SpIslem
        {
            private readonly string _spName;
            private readonly Dictionary<string, string> _param;
            private readonly string con = "Server=DESKTOP-SPO32LR\\SQLEXPRESS;Database=AnasCompany;Trusted_Connection=true;TrustServerCertificate=True";

            byte[] _fileData;
            string _fileExt;

            public SpIslem(string spName)
            {
                _spName = spName;
                _param = new Dictionary<string, string>();
            }

            public void AddParam(string key, object value)
            {
                _param[key] = value?.ToString();
            }

            public void AddFile(byte[] data, string ext)
            {
                _fileData = data;
                _fileExt = ext;
            }

            public string Buildxml()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append("<Root>");
                foreach (var item in _param)
                {
                    builder.AppendFormat("<{0}>{1}</{0}>", item.Key, item.Value);
                }
                builder.Append("</Root>");
                return builder.ToString();
            }

            public void Excute()
            {
                using (SqlConnection sqlConnection = new SqlConnection(con))
                using (SqlCommand command = new SqlCommand(_spName, sqlConnection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@XmlParam", Buildxml());

                    if (_fileData != null)
                    {
                        command.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = _fileData;
                        command.Parameters.Add("@FileExt", SqlDbType.NVarChar).Value = _fileExt;
                    }

                    sqlConnection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public UserForm()
        {
            InitializeComponent();
            FillTheTable();

        }

        private void FillTheTable()
        {
            SelectBase select = new SelectBase();
            SpSql sp = select.GetSql("Query.Clinic");
            DataTable dt = DbHelper.ExecuteSpSql(sp);
            gridControl1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SpIslem spIslem = new SpIslem("Clinic_Kaydet");
            spIslem.AddParam("Id", 0);
            spIslem.AddParam("CLINIC_NAME", texName.Text);
            spIslem.AddParam("IS_ACTIVE", checkBox1.Checked ? 1 : 0);
            spIslem.AddParam("FileName", txtFileName.Text);
            spIslem.AddParam("FileData", buffer);

            if (buffer != null)
                spIslem.AddFile(buffer, extn);

            spIslem.Excute();
            MessageBox.Show("Kaydedildi");
            FillTheTable();
        }

        string evrak = string.Empty;
        byte[] buffer;
        string extn = "";

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Upload a file";
            fdlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            fdlg.Filter = "All files (*.*)|*.*";
            fdlg.RestoreDirectory = true;

            if (fdlg.ShowDialog() != DialogResult.OK)
                return;

            evrak = fdlg.FileName;
            txtFileName.Text = Path.GetFileName(evrak);
            extn = fdlg.FileName;

            using (Stream stream = File.OpenRead(extn))
            {
                buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);
                extn = new FileInfo(evrak).Extension;
            }

            MessageBox.Show("File Uploaded");

        }

        private void lblbtNext_Click(object sender, EventArgs e)
        {
            gridView1.MoveNext();
        }

        private void lblbtnPrevious_Click(object sender, EventArgs e)
        {
            gridView1.MovePrev();
        }

        private void gridView1_FocusedRowChanged_1(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle >= 0)
            {
                // استخدم GetRowCellValue لتجنب خطأ أسماء أعمدة الـ DataTable
                object fileName = gridView1.GetRowCellValue(e.FocusedRowHandle, "FileName");
                object clinicName = gridView1.GetRowCellValue(e.FocusedRowHandle, "CLINIC_NAME");
                object isActive = gridView1.GetRowCellValue(e.FocusedRowHandle, "IS_ACTIVE");

                txtFileName.Text = fileName?.ToString() ?? "";
                texName.Text = clinicName?.ToString() ?? "";

                if (isActive != null && isActive != DBNull.Value)
                {
                    checkBox1.Checked = Convert.ToBoolean(isActive);
                }
            }
        }
    }
}
