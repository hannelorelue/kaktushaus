using Kaktushaus.Resources.Strings;

namespace Kaktushaus.ViewModels;

internal static class CareStatusHelper
{
    internal static string FormatLast(DateTime? utc) =>
        utc is null ? AppResources.NotRecorded : utc.Value.ToLocalTime().ToString("d");

    internal static (string range, Color color) ComputeNextDue(DateTime? lastUtc, int intervalDays)
    {
        if (lastUtc is null || intervalDays == 0)
            return (AppResources.NotRecorded, Colors.Gray);

        var nextDue = lastUtc.Value.ToLocalTime().Date.AddDays(intervalDays);
        var today = DateTime.Today;
        var daysLeft = (nextDue - today).Days;

        var start = nextDue.AddDays(-2);
        var end = nextDue.AddDays(2);
        var range = start.Month == end.Month
            ? $"{start:MMM d}–{end:d}"
            : $"{start:MMM d}–{end:MMM d}";

        var color = daysLeft < 0  ? Color.FromArgb("#DC3232")
                  : daysLeft <= 3 ? Color.FromArgb("#CC8800")
                  : Color.FromArgb("#2E8B2E");

        return (range, color);
    }
}
