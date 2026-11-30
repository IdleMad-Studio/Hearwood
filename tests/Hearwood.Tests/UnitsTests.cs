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
    [InlineData("A 2TB drive, 5 MB and 10 KB.", "A two terabyte drive, five megabytes and ten kilobytes.")]
    public void A_unit_after_a_number_is_read_as_words(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("It weighs 1 kg, he is 1 ft taller.", "It weighs one kilogram, he is one foot taller.")]
    [InlineData("It weighs 1.0 kg, he is 6 ft tall.", "It weighs one point zero kilograms, he is six feet tall.")]
    [InlineData("A 60 kW system and an 8 km walk.", "A sixty kilowatt system and an eight kilometre walk.")]
    [InlineData("A 5000mAh battery.", "A five thousand milliamp hour battery.")]
    public void A_unit_is_singular_after_one_and_after_a_or_an(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Drive at 100 km/h.", "Drive at one hundred kilometres per hour.")]
    [InlineData("Give 200 mg/kg daily.", "Give two hundred milligrams per kilogram daily.")]
    [InlineData("At 60 mph and 1 km/h.", "At sixty miles per hour and one kilometre per hour.")]
    public void A_unit_over_a_listed_unit_is_read_with_per(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Add 2.5g, a 7.5W charger, a 2.0L engine and 1.5V.",
        "Add two point five grams, a seven point five watt charger, a two point zero litre engine and one point five volts.")]
    public void A_one_letter_unit_is_read_after_a_decimal(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("The wall is 1.5m high.", "The wall is one point five m high.")]
    [InlineData("At 1.2m/s it drew 2.5A.", "At one point two m/s it drew two point five A.")]
    public void A_letter_that_is_often_not_a_unit_is_only_spaced_from_a_decimal(string text, string spoken) =>
        Assert.Equal(spoken, EnglishNumbers.Spell(text));

    [Theory]
    [InlineData("Seat 14A, US 31W, a 16V engine, the 1220L and 9N-AEX.")]          // one letter after a whole number
    [InlineData("He ran 100m, 50 m and 5 g, for 5m people in 1h 30m.")]            // m, and any spaced letter
    [InlineData("The P-40N, Qwen3-TTS-12Hz, v3.5GB and pocket/100m/model.")]       // codes, names and paths
    [InlineData("It is 65 Ma old, a 6.5 Mw quake, 39 HR, 2017 Ms. Jones, 244Cm and 20 mM.")] // other case, other meaning
    [InlineData("See 7 Pa. 185, 990 mb, 2 kb, 6 Mb and 880mw.")]                   // units left out as ambiguous
    [InlineData("Use 5W-30 oil, a 6 ft-diameter prop, 30mm-70mm.")]                // a hyphen after the unit
    [InlineData("A 10 m2 room, 5 km² and 75 ms/frame.")]                           // a digit, "²" or unlisted "/" after it
    [InlineData("At 13:30 hrs, $1.5M, 4K video, 5M users and 1.5x.")]
    public void Look_alikes_are_left_as_written(string text) =>
        Assert.Equal(text, Units.Expand(text));

    /// <summary>Known limit: a decimal code that ends in a listed one-letter unit is read as one.</summary>
    [Fact]
    public void A_decimal_code_ending_in_a_unit_letter_is_read_as_one() =>
        Assert.Equal("Wi-Fi 802.11 grams", Units.Expand("Wi-Fi 802.11g"));
}
