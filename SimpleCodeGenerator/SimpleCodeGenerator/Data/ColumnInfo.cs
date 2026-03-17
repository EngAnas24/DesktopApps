namespace SimpleCodeGenerator.Data
{
    public class ColumnInfo
    {
        public string ColumnName { get; set; }
        public string SqlType { get; set; }
        public bool IsNullable { get; set; }
        public bool IsPrimaryKey { get; set; }
    }
}
