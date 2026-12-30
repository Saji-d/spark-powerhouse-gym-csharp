using System;

namespace SPG
{
    public static class MembershipHelper
    {
        public static bool IsActive(DateTime expiry)
        {
            return expiry >= DateTime.Today;
        }
    }
}
