using System.Collections.Generic;
using System.Text;
using SimpleCodeGenerator.Data;

namespace SimpleCodeGenerator.Generators
{
    public class StoredProcedureGenerator
    {
        public string GenerateInsert(string tableName, List<ColumnInfo> columns)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"CREATE PROCEDURE sp_{tableName}_Insert");
            foreach (var col in columns)
            {
                if (!col.IsPrimaryKey)
                    sb.AppendLine($"@{col.ColumnName} {col.SqlType},");
            }

            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"INSERT INTO {tableName} VALUES (...)");
            sb.AppendLine("END");

            return sb.ToString();
        }
    }
}
