namespace SPG
{
    public static class SqlHelper
    {
        public static string Clean(string value)
        {
            return value == null ? string.Empty : value.Replace("'", "''");
        }
    }
}
