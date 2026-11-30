using System.Text.RegularExpressions;

namespace Hearwood.Text;

/// <summary>Words whose period does not end a sentence, because a name or more of the sentence follows.</summary>
public static partial class Abbreviations
{
    /// <summary>
    /// True for initials ("J." or "U.S.S."), titles ("Mr.", "DR.", "MR.") and "vs.", "e.g.", "i.e.",
    /// with any opening quote or bracket. Titles match in any case, initials only as capitals. Only the
    /// last word of the text counts. Hearwood's own exception: "ms." in lower case after a number is milliseconds,
    /// not the title ("500 ms. Then"); "2017 Ms. Jones" is still the title. In Wikipedia and news text every
    /// lower-case "ms." after a number was the unit and every "Ms." the title.
    /// </summary>
    public static bool EndsWithAbbreviation(string text)
    {
        var trimmed = text.TrimEnd();
        int cut = trimmed.LastIndexOfAny([' ', '\t', '\r', '\n']) + 1;
        var last = trimmed[cut..];
        if (!Pattern().IsMatch(last))
            return false;
        var before = trimmed[..cut].TrimEnd();
        return !(last == "ms." && before.Length > 0 && char.IsAsciiDigit(before[^1]));
    }

    [GeneratedRegex(@"^[""“‘'(\[]*(?:(?:\p{Lu}\.)+|(?i:mr|mrs|ms|dr|prof|st|sr|jr|mt|rev|gen|col|capt|lt|sgt|vs|e\.g|i\.e)\.)$")]
    private static partial Regex Pattern();
}
