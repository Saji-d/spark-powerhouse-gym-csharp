namespace SPG
{
    public static class NumberHelper
    {
        public static int ToInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }
    }
}
