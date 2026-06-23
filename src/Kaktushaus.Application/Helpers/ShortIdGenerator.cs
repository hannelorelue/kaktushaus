using System.Text.RegularExpressions;

namespace Kaktushaus.Application.Helpers;

public static class ShortIdGenerator
{
    private static readonly Regex ValidPattern =
        new(@"^[a-z0-9][a-z0-9\-]{2,19}$", RegexOptions.Compiled);

    public static string Generate(string? latinName, IEnumerable<string> existingIds)
    {
        var prefix = ExtractPrefix(latinName);
        var maxNum = existingIds
            .Select(ParseNumber)
            .DefaultIfEmpty(0)
            .Max();
        return $"{prefix}-{maxNum + 1:D4}";
    }

    public static bool IsValid(string id) => ValidPattern.IsMatch(id);

    private static string ExtractPrefix(string? latinName)
    {
        if (string.IsNullOrWhiteSpace(latinName))
            return "kak";

        var letters = latinName
            .TrimStart()
            .TakeWhile(c => c != ' ')
            .Where(char.IsLetter)
            .Take(3)
            .Select(char.ToLower)
            .ToArray();

        return letters.Length >= 3
            ? new string(letters)
            : (new string(letters) + "kak")[..3];
    }

    private static int ParseNumber(string id)
    {
        var lastDash = id.LastIndexOf('-');
        if (lastDash < 0 || lastDash >= id.Length - 1) return 0;
        return int.TryParse(id[(lastDash + 1)..], out var n) ? n : 0;
    }
}
