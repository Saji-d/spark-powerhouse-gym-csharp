namespace SPG
{
    public static class CalcHelper
    {
        public static decimal ApplyDiscount(decimal amount, decimal percent)
        {
            return amount - (amount * percent / 100m);
        }
    }
}
