using System.Text.RegularExpressions;

namespace Hearwood.Text;

/// <summary>
/// Units after a number written out as words ("3.5kW" is "3.5 kilowatts", "100 km/h" is "100 kilometres per hour"),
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
/// hyphen ("5W-30", "6 ft-diameter"), a digit or "²" ("m2", "km²"), or a "/" before anything but a listed unit ("km/x").
/// A unit is singular after exactly 1, after "a" or "an" ("a 60 kW system" is "a 60 kilowatt system") and after
/// "per"; plural otherwise. Australian spelling, as in the rest of the app.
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
        ["km"] = Plain("kilometre"), ["KM"] = Plain("kilometre"), ["Km"] = Plain("kilometre"),
        ["cm"] = Plain("centimetre"),
        ["mm"] = Plain("millimetre"),
        ["mi"] = Plain("mile"),
        ["ft"] = new("foot", "feet"),
        ["kg"] = Plain("kilogram"), ["KG"] = Plain("kilogram"), ["Kg"] = Plain("kilogram"),
        ["mg"] = Plain("milligram"),
        ["lb"] = Plain("pound"), ["lbs"] = Plain("pound"),
        ["oz"] = Plain("ounce"),
        ["ml"] = Plain("millilitre"), ["mL"] = Plain("millilitre"),
        ["ms"] = Plain("millisecond"),
        ["sec"] = Plain("second"), ["secs"] = Plain("second"),
        ["min"] = Plain("minute"), ["mins"] = Plain("minute"),
        ["hr"] = Plain("hour"), ["hrs"] = Plain("hour"),
        ["mph"] = new("mile per hour", "miles per hour"), ["MPH"] = new("mile per hour", "miles per hour"),
        ["kph"] = new("kilometre per hour", "kilometres per hour"), ["KPH"] = new("kilometre per hour", "kilometres per hour"),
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
        ["g"] = Plain("gram"), ["L"] = Plain("litre"), ["W"] = Plain("watt"), ["V"] = Plain("volt"),
    };

    /// <summary>Letters only spaced from a decimal they are glued to, and not read: each is too often something else.</summary>
    static readonly string[] DecimalSpaced = ["m", "l", "A", "N", "J", "Pa", "VA", "kL"];

    /// <summary>What may follow a "/" after a unit, in the singular: "km/h" is "kilometres per hour".</summary>
    static readonly Dictionary<string, string> PerWords = new(StringComparer.Ordinal)
    {
        ["h"] = "hour", ["hr"] = "hour", ["s"] = "second", ["sec"] = "second", ["min"] = "minute",
        ["day"] = "day", ["wk"] = "week", ["week"] = "week", ["yr"] = "year", ["year"] = "year",
        ["kg"] = "kilogram", ["g"] = "gram", ["L"] = "litre", ["l"] = "litre", ["mL"] = "millilitre", ["ml"] = "millilitre",
        ["dL"] = "decilitre", ["mol"] = "mole", ["m"] = "metre", ["km"] = "kilometre", ["cm"] = "centimetre",
    };

    /// <summary>The text with each unit after a number written out; text without digits comes back unchanged.</summary>
    public static string Expand(string text) =>
        text.Any(char.IsAsciiDigit) ? Pattern.Replace(text, m => Say(m, text)) : text;

    static string Say(Match m, string text)
    {
        var g = m.Groups;
        string number = g["num"].Value + g["frac"].Value;
        if (g["spaced"].Success)
            return number + " " + m.Value[number.Length..];

        var unit = g["unit"].Success ? Words[g["unit"].Value] : DecimalWords[g["dec"].Value];
        bool one = g["num"].Value == "1" && !g["frac"].Success || AfterArticle(text, m.Index);
        var spoken = number + " " + (one ? unit.One : unit.Many);
        return g["per"].Success ? spoken + " per " + PerWords[g["per"].Value] : spoken;
    }

    /// <summary>Whether the word just before <paramref name="at"/> is "a" or "an": "a 60 kW system" is attributive.</summary>
    static bool AfterArticle(string text, int at) => ArticleBefore().IsMatch(text.AsSpan(0, at));

    [GeneratedRegex(@"(?<![\p{L}\p{N}_])(?i:an?)\s+$")]
    private static partial Regex ArticleBefore();

    static string Alternation(IEnumerable<string> keys) =>
        string.Join("|", keys.OrderByDescending(k => k.Length).Select(Regex.Escape));

    // A number not inside another number, a code or a path: not after a letter, digit, ".", ",", ":", "/", "#" or money
    // sign, nor after a word joined to it by a hyphen ("P-40N", "E3-1220L"); a range's second number ("5-10kg") is
    // fine. Then a listed unit, glued or after one space; or, glued to a decimal only, a one-letter unit or a letter that
    // is only spaced. A "/" may follow only with a listed unit after it. Nothing may follow that continues the word:
    // a letter, digit (also "²"), "/" or hyphen.
    static readonly string PatternText =
        @"(?<![\p{L}\p{N}_.,:/#$£€¥]|\p{L}[\p{L}\p{N}]*[-–])"
        + @"(?<num>[0-9]{1,3}(?:,[0-9]{3})+(?![0-9])|[0-9]+)(?<frac>\.[0-9]+)?"
        + @"(?:[   ]?(?<unit>" + Alternation(Words.Keys) + @")"
        + @"|(?(frac)(?:(?<dec>" + Alternation(DecimalWords.Keys) + @")|(?<spaced>" + Alternation(DecimalSpaced) + @"))|(?!)))"
        + @"(?:/(?<per>" + Alternation(PerWords.Keys) + @"))?"
        + @"(?![\p{L}\p{N}_/]|[-–])";

    static readonly Regex Pattern = new(PatternText, RegexOptions.Compiled);
}
