using System.Collections.Generic;
using System.Text;
using SimpleCodeGenerator.Data;
using SimpleCodeGenerator.Helpers;

namespace SimpleCodeGenerator.Generators
{
    public class EntityGenerator
    {
        public string Generate(string tableName, List<ColumnInfo> columns)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"public class {tableName}");
            sb.AppendLine("{");

            foreach (var col in columns)
            {
                string type = SqlTypeMapper.ToCSharp(col.SqlType, col.IsNullable);
                sb.AppendLine($"    public {type} {col.ColumnName} {{ get; set; }}");
            }

            sb.AppendLine("}");

            return sb.ToString();
        }
    }
}
