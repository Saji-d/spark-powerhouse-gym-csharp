namespace SPG
{
    public static class CommonHelper
    {
        public static string SafeString(string value)
        {
            return value ?? string.Empty;
        }
    }
}
