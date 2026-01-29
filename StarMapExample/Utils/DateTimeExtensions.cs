using System;

namespace StarMapExample.Utils
{
    internal static class DateTimeExtensions
    {
        public static double ToJulianDate(this DateTime date)
        {
            return date.ToModifyJulianDate() + 2400000.5;
        }

        public static double ToModifyJulianDate(this DateTime date)
        {
            DateTime mjdEpoch = new DateTime(1858, 11, 17, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan timeSpan = date.ToUniversalTime() - mjdEpoch;
            return timeSpan.TotalDays;
        }

        public static DateTime FromModifiedJulianDate(this double mjd)
        {
            DateTime mjdEpoch = new DateTime(1858, 11, 17, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan timeSpan = TimeSpan.FromDays(mjd);
            return mjdEpoch.Add(timeSpan);
        }

        public static DateTime FromJulianDate(this double jd)
        {
            double mjd = jd - 2400000.5;
            return mjd.FromModifiedJulianDate();
        }
    }
}
