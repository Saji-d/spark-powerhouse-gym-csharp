namespace SPG
{
    public static class PasswordHelper
    {
        public static bool IsStrong(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 6;
        }
    }
}
