namespace SPG
{
    public static class SearchHelper
    {
        public static bool ContainsIgnoreCase(string source, string term)
        {
            return source != null && term != null && source.IndexOf(term, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
