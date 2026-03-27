using NodaTime;
using System.Text;

namespace BuildFactory.Utility
{
    public static class PeriodExtensions
    {
        public static string ToHumanReadableString(this Period? period)
        {
            if (period == null) throw new ArgumentNullException(nameof(period));

            var sb = new StringBuilder();
            Period normalized = period.Normalize();
            AppendUnit(sb, normalized.Years, "year");
            AppendUnit(sb, normalized.Months, "month");
            AppendUnit(sb, normalized.Weeks, "week");
            AppendUnit(sb, normalized.Days, "day");
            AppendUnit(sb, (int)normalized.Hours, "hour");
            AppendUnit(sb, (int)normalized.Minutes, "minute");
            AppendUnit(sb, (int)normalized.Seconds, "second");
            AppendUnit(sb, (int)normalized.Milliseconds, "millisecond");
            AppendUnit(sb, (int)normalized.Ticks, "tick");

            if (sb.Length == 0)
                return "instant";

            return sb.ToString().TrimEnd(',', ' ');
        }

        private static void AppendUnit(StringBuilder sb, int value, string unitName)
        {
            if (value != 0)
            {
                sb.Append($"{value} {unitName}");
                if (Math.Abs(value) != 1)
                    sb.Append("s");
                sb.Append(", ");
            }
        }
    }
}
