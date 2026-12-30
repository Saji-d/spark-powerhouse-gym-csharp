namespace SPG
{
    public static class TextHelper
    {
        public static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= max) return value;
            return value.Substring(0, max);
        }
    }
}
