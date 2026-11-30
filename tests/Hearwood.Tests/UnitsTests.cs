using Hearwood.Text;

namespace Hearwood.Tests;

/// <summary>
/// Units after a number, as <see cref="EnglishNumbers.Spell"/> reads them, and the look-alikes that must stay as
/// written. The look-alikes come from a scan of Wikipedia and news text.
/// </summary>
public class UnitsTests
{
    [Theory]
    [InlineData("It draws 3.5kW.", "It draws three point five kilowatts.")]
    [InlineData("It draws 3.5KW or 3.5kw.", "It draws three point five kilowatts or three point five kilowatts.")]
    [InlineData("Between 2kW and 3 kW.", "Between two kilowatts and three kilowatts.")]
    [InlineData("A 2.4GHz radio and 5 Mhz.", "A two point four gigahertz radio and five megahertz.")]
    [InlineData("It took 500 ms, then 5 mins.", "It took five hundred milliseconds, then five minutes.")]
    [InlineData("It spins at 7200 rpm.", "It spins at seven thousand two hundred RPM.")]
    [InlineData("It used 1,500 kWh.", "It used one thousand five hundred kilowatt hours.")]
    [InlineData("It weighs 20 kg.", "It weighs twenty kilograms.")]
    [InlineData("From 5-10kg.", "From five to ten kilograms.")]
    [InlineData("From 1.5-2.5kW.", "From one point five to two point five kilowatts.")]
    [InlineData("A 2TB drive, 5 MB and 10 KB.", "A two terabyte drive, five megabytes and ten kilobytes.")]
    public void A_unit_after_a_number_is_read_as_words(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("It weighs 1 kg, he is 1 ft taller.", "It weighs one kilogram, he is one foot taller.")]
    [InlineData("It weighs 1.0 kg, he is 6 ft tall.", "It weighs one point zero kilograms, he is six feet tall.")]
    [InlineData("A 60 kW system and an 8 km walk.", "A sixty kilowatt system and an eight kilometer walk.")]
    [InlineData("A 5000mAh battery.", "A five thousand milliamp hour battery.")]
    [InlineData("He said: \"An 8 km walk.\" It was. A 5 kg bag.", "He said: \"An eight kilometer walk.\" It was. A five kilogram bag.")]
    [InlineData("Examples: A 70 kg man.", "Examples: A seventy kilogram man.")]
    public void A_unit_is_singular_after_one_and_after_a_or_an(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Take Vitamin A 500 mg daily.", "Take Vitamin A five hundred milligrams daily.")]
    [InlineData("Grade A 10 kg sacks and PLAN AN 5 kg one.", "Grade A ten kilograms sacks and PLAN AN five kilograms one.")]
    public void A_capital_A_label_is_not_an_article(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Drive at 100 km/h.", "Drive at one hundred kilometers per hour.")]
    [InlineData("Give 200 mg/kg daily.", "Give two hundred milligrams per kilogram daily.")]
    [InlineData("At 60 mph and 1 km/h.", "At sixty miles per hour and one kilometer per hour.")]
    public void A_unit_over_a_listed_unit_is_read_with_per(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("It is 1234 km long.", "It is one thousand two hundred thirty-four kilometers long.")]
    [InlineData("It is 1850 kg, a 1999 mAh cell.", "It is one thousand eight hundred fifty kilograms, a one thousand nine hundred ninety-nine milliamp hour cell.")]
    [InlineData("At 1300 hrs we left.", "At thirteen hundred hours we left.")]
    public void A_number_before_a_unit_is_counted_except_before_hours(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("It is -1300 kJ/mol.", "It is minus one thousand three hundred kilojoules per mole.")]
    [InlineData("It fell to −1500 km.", "It fell to minus one thousand five hundred kilometers.")]
    [InlineData("It weighs 1200-1850 kg.", "It weighs twelve hundred to eighteen fifty kilograms.")]
    [InlineData("It weighs 1200 – 1850 kg.", "It weighs twelve hundred to eighteen fifty kilograms.")]
    public void A_sign_or_range_before_the_number_is_left_for_Spell_to_read(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("He is 15 ft. tall.", "He is fifteen feet tall.")]
    [InlineData("He is 6 ft. Tall men stoop.", "He is six feet. Tall men stoop.")]
    [InlineData("It took 500 ms. 20 more failed.", "It took five hundred milliseconds. twenty more failed.")] // a stop the splitter missed
    public void An_abbreviations_period_is_dropped_when_the_sentence_goes_on(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Add 2.5g, a 7.5W charger, a 2.0L engine and 1.5V.",
        "Add two point five grams, a seven point five watt charger, a two point zero liter engine and one point five volts.")]
    public void A_one_letter_unit_is_read_after_a_decimal(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("The wall is 1.5m high.", "The wall is one point five m high.")]
    [InlineData("At 1.2m/s it drew 2.5A.", "At one point two m/s it drew two point five A.")]
    public void A_letter_that_is_often_not_a_unit_is_only_spaced_from_a_decimal(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Sizes 2.5mm-3.5mm, 1.5kW-2kW.", "Sizes 2.5 mm-3.5 mm, 1.5 kW-2kW.")]
    [InlineData("Take 2.5mg/dose, 2.5GB/month, a 2.5kg-capacity bin.", "Take 2.5 mg/dose, 2.5 GB/month, a 2.5 kg-capacity bin.")]
    public void A_decimal_glued_to_a_unit_not_read_is_still_spaced(string text, string expanded) =>
        Assert.Equal(expanded, Units.Expand(text));

    [Theory]
    [InlineData("Seat 14A, US 31W, a 16V engine, the 1220L and 9N-AEX.")]          // one letter after a whole number
    [InlineData("He ran 100m, 50 m and 5 g, for 5m people in 1h 30m.")]            // m, and any spaced letter
    [InlineData("The P-40N, Qwen3-TTS-12Hz, v3.5GB and pocket/100m/model.")]       // codes, names and paths
    [InlineData("It is 65 Ma old, a 6.5 Mw quake, 39 HR, 2017 Ms. Jones, 244Cm and 20 mM.")] // other case, other meaning
    [InlineData("See 7 Pa. 185, 990 mb, 2 kb, 6 Mb and 880mw.")]                   // units left out as ambiguous
    [InlineData("Use 5W-30 oil, a 6 ft-diameter prop, 30mm-70mm.")]                // a hyphen after the unit
    [InlineData("A 10 m2 room, 5 km² and 75 ms/frame.")]                           // a digit, "²" or unlisted "/" after it
    [InlineData("Get 100MB.zip, 5 kg's worth.")]                                   // a dot or apostrophe before a letter
    [InlineData("At 13:30 hrs, $1.5M, 4K video, 5M users and 1.5x.")]
    [InlineData("Upgrade to 2.0rc, the 3.5th or 1.5beta at 7.30pm.")]
    public void Look_alikes_are_left_as_written(string text) =>
        Assert.Equal(text, Units.Expand(text));

    [Fact]
    public void Money_and_times_with_letters_are_read_as_before() =>
        Assert.Equal("A one point five million dollars deal and seven thirty p.m.", EnglishNumbers.Spell("A $1.5M deal and 7.30pm."));

    /// <summary>Known limit: a decimal code that ends in a listed one-letter unit is read as one.</summary>
    [Fact]
    public void A_decimal_code_ending_in_a_unit_letter_is_read_as_one() =>
        Assert.Equal("Wi-Fi 802.11 grams", Units.Expand("Wi-Fi 802.11g"));

    /// <summary>Known limit: used as an adjective without "a" or "an", a unit is plural.</summary>
    [Fact]
    public void A_unit_used_as_an_adjective_without_an_article_is_plural() =>
        Assert.Equal("The sixty kilowatts system.", EnglishNumbers.Spell("The 60 kW system."));

    [Fact]
    public void A_unit_is_timed_by_its_spoken_words()
    {
        // After a number, "km/h" weighs what "kilometers per hour" does; a glued "3.5kW" what "3.5" and "kilowatts" do as one word.
        Assert.Equal(SpeechPlan.Weight("kilometers") + SpeechPlan.Weight("per") + SpeechPlan.Weight("hour"), SpeechPlan.Weight("km/h", "100"));
        Assert.Equal(SpeechPlan.Weight("3.5") + SpeechPlan.Weight("kilowatts") - SpeechPlan.Weight(""), SpeechPlan.Weight("3.5kW", "draws"));
        // Not after a number, it is not a unit read as words.
        Assert.Equal(SpeechPlan.Weight("km/h"), SpeechPlan.Weight("km/h", "the"));
    }

    [Fact]
    public void Highlighting_weighs_a_unit_by_its_spoken_words()
    {
        var piece = Assert.Single(SpeechPlan.Build("Drive at 100 km/h past the gate."));
        var unit = piece.Words.Single(w => w.Start == "Drive at 100 ".Length);
        Assert.Equal(SpeechPlan.Weight("km/h", "100"), unit.Weight);
    }
}
