using System.Text;

namespace SimpleCodeGenerator.Generators
{
    public class RepositoryGenerator
    {
        public string Generate(string tableName)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"public class {tableName}Repository");
            sb.AppendLine("{");
            sb.AppendLine($"    public void Insert({tableName} entity) {{ }}");
            sb.AppendLine($"    public void Update({tableName} entity) {{ }}");
            sb.AppendLine($"    public void Delete(int id) {{ }}");
            sb.AppendLine($"    public {tableName} GetById(int id) {{ return null; }}");
            sb.AppendLine("}");

            return sb.ToString();
        }
    }
}
