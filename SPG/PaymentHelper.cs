namespace SPG
{
    public static class PaymentHelper
    {
        public static string FormatAmount(decimal amount)
        {
            return amount.ToString("0.00");
        }
    }
}
