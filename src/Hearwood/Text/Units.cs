using System.Text.RegularExpressions;

namespace Hearwood.Text;

/// <summary>
/// Units after a number written out as words ("3.5kW" is "3.5 kilowatts", "100 km/h" is "100 kilometers per hour"),
/// for <see cref="EnglishNumbers.Spell"/> to read the number. ptts reads a unit symbol letter by letter and badly: "kW"
/// garbled or cut off by the model's end of speech, "500 ms" as "miss", "50g" as "50 degrees", and a decimal glued to
/// letters as two numbers with a pause of over a second.
/// <para>
/// The table and its rules were checked against about 300,000 Wikipedia and news articles. Each unit matches in the
/// case it is written; another spelling is listed only where nothing else in that corpus used it ("KW", "Mhz"), so
/// "65 Ma" (million years), "39 HR" (home runs), "2017 Ms. Jones" and "244Cm" (curium) stay as written. A one-letter
/// unit (g, L, W, V) is read only straight after a decimal ("7.5W", "2.0L"): after a whole number it is more often
/// a route, a model or a car number ("US 31W", "16V" valves, "Xeon 1220L"). The letters that are rarely units after
/// any number (m: millions, minutes; A, N, J, l) and the units the corpus showed were mostly something else (Pa, VA,
/// kL) are only spaced from a decimal, so the decimal is read without the pause and ptts reads the letter.
/// </para>
/// <para>
/// Not read: a number inside a code or name ("P-40N", "E3-1220L", "TTS-12Hz", "pocket/100m"), and a unit followed by a
/// hyphen ("5W-30", "6 ft-diameter"), a digit or "²" ("m2", "km²"), a "/" before anything but a listed unit ("km/x"),
/// or a dot or apostrophe joined to a letter ("100MB.zip", "5 kg's"). A decimal glued to a unit that is not read for
/// one of these reasons is still spaced from it ("2.5mm-3.5mm"), as is any listed unit.
/// </para>
/// <para>
/// A unit is singular after exactly 1, after the article "a" or "an" ("a 60 kW system" is "a 60 kilowatt system";
/// "A" or "An" counts only where a sentence starts, so "Vitamin A 500 mg" stays plural) and after "per"; plural
/// otherwise, also where it is used as an adjective without "a" ("the 60 kW system"). A four-digit number before a unit
/// is counted rather than read as a year ("1850 kg" is "one thousand eight hundred fifty"), except before hours,
/// where it is a 24-hour time ("1300 hrs" is "thirteen hundred hours"). The period of an abbreviated unit is dropped
/// when the sentence goes on in lower case ("15 ft. tall"). Spelling is American, like the number words: the voice
/// says "kilometres" and "kilometers" the same, and these words are never shown.
/// </para>
/// </summary>
public static partial class Units
{
    sealed record Unit(string One, string Many);

    static Unit Same(string word) => new(word, word);
    static Unit Plain(string one) => new(one, one + "s");

    /// <summary>Units read after any number, glued or after one space; the keys match case-sensitively.</summary>
    static readonly Dictionary<string, Unit> Words = new(StringComparer.Ordinal)
    {
        ["km"] = Plain("kilometer"), ["KM"] = Plain("kilometer"), ["Km"] = Plain("kilometer"),
        ["cm"] = Plain("centimeter"),
        ["mm"] = Plain("millimeter"),
        ["mi"] = Plain("mile"),
        ["ft"] = new("foot", "feet"),
        ["kg"] = Plain("kilogram"), ["KG"] = Plain("kilogram"), ["Kg"] = Plain("kilogram"),
        ["mg"] = Plain("milligram"),
        ["lb"] = Plain("pound"), ["lbs"] = Plain("pound"),
        ["oz"] = Plain("ounce"),
        ["ml"] = Plain("milliliter"), ["mL"] = Plain("milliliter"),
        ["ms"] = Plain("millisecond"),
        ["sec"] = Plain("second"), ["secs"] = Plain("second"),
        ["min"] = Plain("minute"), ["mins"] = Plain("minute"),
        ["hr"] = Plain("hour"), ["hrs"] = Plain("hour"),
        ["mph"] = new("mile per hour", "miles per hour"), ["MPH"] = new("mile per hour", "miles per hour"),
        ["kph"] = new("kilometer per hour", "kilometers per hour"), ["KPH"] = new("kilometer per hour", "kilometers per hour"),
        ["rpm"] = Same("RPM"), ["RPM"] = Same("RPM"),
        ["psi"] = Same("PSI"), ["PSI"] = Same("PSI"),
        ["BTU"] = Plain("BTU"), ["Btu"] = Plain("BTU"),
        ["kW"] = Plain("kilowatt"), ["KW"] = Plain("kilowatt"), ["kw"] = Plain("kilowatt"),
        ["MW"] = Plain("megawatt"),
        ["mW"] = Plain("milliwatt"),
        ["GW"] = Plain("gigawatt"),
        ["Wh"] = new("watt hour", "watt hours"),
        ["kWh"] = new("kilowatt hour", "kilowatt hours"), ["KWH"] = new("kilowatt hour", "kilowatt hours"), ["Kwh"] = new("kilowatt hour", "kilowatt hours"),
        ["MWh"] = new("megawatt hour", "megawatt hours"), ["MWH"] = new("megawatt hour", "megawatt hours"),
        ["GWh"] = new("gigawatt hour", "gigawatt hours"),
        ["TWh"] = new("terawatt hour", "terawatt hours"),
        ["kVA"] = new("kilovolt-amp", "kilovolt-amps"), ["KVA"] = new("kilovolt-amp", "kilovolt-amps"),
        ["mA"] = Plain("milliamp"),
        ["mAh"] = new("milliamp hour", "milliamp hours"),
        ["Hz"] = Same("hertz"), ["hz"] = Same("hertz"),
        ["kHz"] = Same("kilohertz"), ["khz"] = Same("kilohertz"), ["KHz"] = Same("kilohertz"),
        ["MHz"] = Same("megahertz"), ["Mhz"] = Same("megahertz"), ["MHZ"] = Same("megahertz"), ["mhz"] = Same("megahertz"),
        ["GHz"] = Same("gigahertz"), ["Ghz"] = Same("gigahertz"), ["GHZ"] = Same("gigahertz"), ["ghz"] = Same("gigahertz"),
        ["THz"] = Same("terahertz"),
        ["dB"] = Plain("decibel"), ["db"] = Plain("decibel"),
        ["kJ"] = Plain("kilojoule"),
        ["kcal"] = Plain("kilocalorie"),
        ["kPa"] = Plain("kilopascal"),
        ["kB"] = Plain("kilobyte"), ["KB"] = Plain("kilobyte"),
        ["MB"] = Plain("megabyte"),
        ["GB"] = Plain("gigabyte"), ["gb"] = Plain("gigabyte"),
        ["TB"] = Plain("terabyte"),
        ["KiB"] = Plain("kibibyte"), ["MiB"] = Plain("mebibyte"), ["GiB"] = Plain("gibibyte"),
        ["Gb"] = Plain("gigabit"),
        ["kbps"] = new("kilobit per second", "kilobits per second"), ["Kbps"] = new("kilobit per second", "kilobits per second"),
        ["Mbps"] = new("megabit per second", "megabits per second"), ["mbps"] = new("megabit per second", "megabits per second"),
        ["Gbps"] = new("gigabit per second", "gigabits per second"), ["gbps"] = new("gigabit per second", "gigabits per second"),
    };

    /// <summary>One-letter units, read only when glued to a decimal.</summary>
    static readonly Dictionary<string, Unit> DecimalWords = new(StringComparer.Ordinal)
    {
        ["g"] = Plain("gram"), ["L"] = Plain("liter"), ["W"] = Plain("watt"), ["V"] = Plain("volt"),
    };

    /// <summary>Letters only spaced from a decimal they are glued to, and not read: each is too often something else.</summary>
    static readonly string[] DecimalSpaced = ["m", "l", "A", "N", "J", "Pa", "VA", "kL"];

    /// <summary>What may follow a "/" after a unit, in the singular: "km/h" is "kilometers per hour".</summary>
    static readonly Dictionary<string, string> PerWords = new(StringComparer.Ordinal)
    {
        ["h"] = "hour", ["hr"] = "hour", ["s"] = "second", ["sec"] = "second", ["min"] = "minute",
        ["day"] = "day", ["wk"] = "week", ["week"] = "week", ["yr"] = "year", ["year"] = "year",
        ["kg"] = "kilogram", ["g"] = "gram", ["L"] = "liter", ["l"] = "liter", ["mL"] = "milliliter", ["ml"] = "milliliter",
        ["dL"] = "deciliter", ["mol"] = "mole", ["m"] = "meter", ["km"] = "kilometer", ["cm"] = "centimeter",
    };

    /// <summary>Units after which a four-digit number is a 24-hour time, read as one ("1300 hrs"), not counted.</summary>
    static readonly HashSet<string> Hours = new(["hr", "hrs"], StringComparer.Ordinal);

    /// <summary>The text with each unit after a number written out; text without digits comes back unchanged.</summary>
    public static string Expand(string text)
    {
        if (!text.Any(char.IsAsciiDigit))
            return text;
        var read = Pattern.Replace(text, m => Say(m, text));
        return DecimalGlued.Replace(read, "$1 $2");
    }

    /// <summary>
    /// Each unit <see cref="Expand"/> reads in <paramref name="text"/>: where its symbol starts, the symbol as written
    /// (with any "/" and the unit after it) and the words said for it. For timing a word by what is said.
    /// </summary>
    public static IEnumerable<(int At, string Written, string Spoken)> Readings(string text)
    {
        if (!text.Any(char.IsAsciiDigit))
            yield break;
        foreach (Match m in Pattern.Matches(text))
        {
            if (m.Groups["spaced"].Success)
                continue;
            int at = UnitStart(m);
            int end = m.Groups["dot"].Success ? m.Groups["dot"].Index : m.Index + m.Length;
            yield return (at, text[at..end], UnitWords(m, text));
        }
    }

    static string Say(Match m, string text)
    {
        var g = m.Groups;
        string number = g["num"].Value + g["frac"].Value;
        if (g["spaced"].Success)
            return number + " " + m.Value[number.Length..];

        var unit = g["unit"].Success ? g["unit"].Value : g["dec"].Value;
        return Number(m, text, unit) + " " + UnitWords(m, text);
    }

    /// <summary>The words for the match's unit, with "per" and the unit after a "/".</summary>
    static string UnitWords(Match m, string text)
    {
        var g = m.Groups;
        var unit = g["unit"].Success ? Words[g["unit"].Value] : DecimalWords[g["dec"].Value];
        bool one = g["num"].Value == "1" && !g["frac"].Success || AfterArticle(text, m.Index);
        var words = one ? unit.One : unit.Many;
        return g["per"].Success ? words + " per " + PerWords[g["per"].Value] : words;
    }

    static int UnitStart(Match m) => m.Groups["unit"].Success ? m.Groups["unit"].Index : m.Groups["dec"].Index;

    /// <summary>
    /// The number as written, or counted when it would otherwise be read as a year: "1850 kg" is a weight. Not
    /// before hours ("1300 hrs" is a time), nor after a sign or dash, which <see cref="EnglishNumbers.Spell"/> needs
    /// to see before the digits: it reads "-1300" as "minus" and counts it, and "1200-1850" or "1200 – 1850" as a range.
    /// </summary>
    static string Number(Match m, string text, string unit)
    {
        var g = m.Groups;
        string num = g["num"].Value;
        bool yearLike = !g["frac"].Success && num.Length == 4 && int.Parse(num) is >= 1100 and <= 1999;
        return yearLike && !Hours.Contains(unit) && !SignBefore().IsMatch(text.AsSpan(0, m.Index))
            ? EnglishNumbers.Counted(num)
            : num + g["frac"].Value;
    }

    /// <summary>A minus, dash or plus just before the number, with one space between at most.</summary>
    [GeneratedRegex(@"[-−–+][   ]?$")]
    private static partial Regex SignBefore();

    /// <summary>
    /// Whether the word just before <paramref name="at"/> is the article "a" or "an": "a 60 kW system" is attributive.
    /// "A" or "An" counts only at the start of a sentence or quote or after a colon, not as a label ("Vitamin A 500 mg").
    /// </summary>
    static bool AfterArticle(string text, int at) => ArticleBefore().IsMatch(text.AsSpan(0, at));

    [GeneratedRegex(@"(?:(?<![\p{L}\p{N}_])an?|(?:^|(?<=[.!?…:][""”’)\]]*\s+)|(?<=[""“‘(\[]))An?)\s+$")]
    private static partial Regex ArticleBefore();

    static string Alternation(IEnumerable<string> keys) =>
        string.Join("|", keys.OrderByDescending(k => k.Length).Select(Regex.Escape));

    // A number not inside another number, a code or a path: not after a letter, digit, ".", ",", ":", "/", "#" or money
    // sign, nor after a word joined to it by a hyphen ("P-40N", "E3-1220L"); a range's second number ("5-10kg") is
    // fine. Then a listed unit, glued or after one space; or, glued to a decimal only, a one-letter unit or a letter that
    // is only spaced. A "/" may follow only with a listed unit after it, and the period of an abbreviation is taken
    // (to be dropped) when a lower-case word follows; before anything else in the same piece it is a sentence end
    // the splitter missed ("500 ms. 20 more"), so it stays. Nothing may follow that continues the word: a letter,
    // digit (also "²"), "/", hyphen, or a dot or apostrophe before a letter.
    static readonly string PatternText =
        @"(?<![\p{L}\p{N}_.,:/#$£€¥]|\p{L}[\p{L}\p{N}]*[-–])"
        + @"(?<num>[0-9]{1,3}(?:,[0-9]{3})+(?![0-9])|[0-9]+)(?<frac>\.[0-9]+)?"
        + @"(?:[   ]?(?<unit>" + Alternation(Words.Keys) + @")"
        + @"|(?(frac)(?:(?<dec>" + Alternation(DecimalWords.Keys) + @")|(?<spaced>" + Alternation(DecimalSpaced) + @"))|(?!)))"
        + @"(?:/(?<per>" + Alternation(PerWords.Keys) + @"))?"
        + @"(?<dot>\.(?=\s+\p{Ll}))?"
        + @"(?![\p{L}\p{N}_/]|[-–]|[.'’]\p{L})";

    static readonly Regex Pattern = new(PatternText, RegexOptions.Compiled);

    /// <summary>
    /// A decimal still glued to any listed unit after <see cref="Pattern"/>, because something after the unit stopped
    /// it being read ("2.5mm-3.5mm", "2.5GB/month"): spaced, so ptts reads the decimal without its long pause.
    /// </summary>
    static readonly Regex DecimalGlued = new(
        @"(?<![\p{L}\p{N}_.$£€¥])([0-9]+\.[0-9]+)("
        + Alternation(Words.Keys.Concat(DecimalWords.Keys).Concat(DecimalSpaced)) + @")(?![\p{L}\p{N}])",
        RegexOptions.Compiled);
}
