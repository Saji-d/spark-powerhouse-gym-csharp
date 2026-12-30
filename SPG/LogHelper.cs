using System;

namespace SPG
{
    public static class LogHelper
    {
        public static string BuildLine(string message)
        {
            return DateTime.Now.ToString("s") + " " + message;
        }
    }
}
