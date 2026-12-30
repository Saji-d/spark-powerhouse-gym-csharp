using System;

namespace SPG
{
    public static class TimeHelper
    {
        public static string Greeting(DateTime time)
        {
            return time.Hour < 12 ? "Good morning" : "Good day";
        }
    }
}
