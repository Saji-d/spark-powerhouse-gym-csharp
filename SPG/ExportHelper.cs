namespace SPG
{
    public static class ExportHelper
    {
        public static string CsvEscape(string value)
        {
            if (value == null) return "";
            return value.Contains(",") ? "\"" + value + "\"" : value;
        }
    }
}
