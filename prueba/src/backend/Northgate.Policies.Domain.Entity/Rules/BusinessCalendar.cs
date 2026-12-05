namespace Northgate.Policies.Domain.Entity.Rules
{
    /// <summary>
    /// Business dates per jurisdiction (requirements.md BR-D). "Today" is the calendar date in the
    /// jurisdiction's time zone, never the agent's local time (A4).
    /// </summary>
    public static class BusinessCalendar
    {
        /// <summary>BR-D1.</summary>
        public static DateOnly Today(DateTime utcNow, string timeZoneId)
        {
            var local = TimeZoneInfo.ConvertTimeFromUtc(EnsureUtc(utcNow), Find(timeZoneId));
            return DateOnly.FromDateTime(local);
        }

        /// <summary>00:00 local time of <paramref name="date"/> in the time zone, as a UTC instant.</summary>
        public static DateTime StartOfDayUtc(DateOnly date, string timeZoneId)
        {
            var localMidnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(localMidnight, Find(timeZoneId));
        }

        public static TimeZoneInfo Find(string timeZoneId) => TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        private static DateTime EnsureUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value.ToUniversalTime()
        };
    }
}
