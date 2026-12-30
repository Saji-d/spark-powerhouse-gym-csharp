namespace SPG
{
    public static class SortHelper
    {
        public static string[] SortNames(string[] names)
        {
            System.Array.Sort(names);
            return names;
        }
    }
}
