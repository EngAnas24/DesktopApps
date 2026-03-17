using System;

namespace SimpleCodeGenerator.Helpers
{
    public static class SqlTypeMapper
    {
        public static string ToCSharp(string sqlType, bool nullable)
        {
            if (string.IsNullOrEmpty(sqlType))
                return "string";

            string type;

            switch (sqlType.ToLower())
            {
                case "int":
                    type = "int";
                    break;

                case "bigint":
                    type = "long";
                    break;

                case "bit":
                    type = "bool";
                    break;

                case "decimal":
                case "numeric":
                case "money":
                case "smallmoney":
                    type = "decimal";
                    break;

                case "float":
                    type = "double";
                    break;

                case "real":
                    type = "float";
                    break;

                case "datetime":
                case "smalldatetime":
                case "date":
                case "datetime2":
                    type = "DateTime";
                    break;

                case "char":
                case "nchar":
                case "varchar":
                case "nvarchar":
                case "text":
                case "ntext":
                    type = "string";
                    break;

                case "uniqueidentifier":
                    type = "Guid";
                    break;

                default:
                    type = "string";
                    break;
            }

            // Nullable handling (C#)
            if (type != "string" && nullable)
            {
                type += "?";
            }

            return type;
        }
    }
}
