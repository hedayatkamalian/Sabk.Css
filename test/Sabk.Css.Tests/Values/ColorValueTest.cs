using Sabk.Css.Values.Types;
using Shouldly;

namespace Sabk.Css.Tests.Values;

public class ColorValueTest
{
    [Theory]
    [InlineData("ff0022", "#ff0022")]
    [InlineData("#99aa22", "#99aa22")]
    public void Should_Accept_Rgb_Hex_String(string input, string desire)
    {
        var color = new RgbColorValue(input);

        color.Value().ShouldBe(desire);
    }

    [Theory]
    [InlineData("ff00xx", "#ff00xx invalid !")]
    [InlineData("#99aa", "#99aa invalid !")]
    public void Should_Show_Invalid_Inputs(string input, string desire)
    {
        var color = new RgbColorValue(input);

        color.Value().ShouldBe(desire);
    }

    [Theory]
    [InlineData(255, 0, 10, "#ff000a")]
    [InlineData(96, 96, 96, "#606060")]
    public void Should_Accept_Rgb_As_byte(byte red, byte green, byte blue, string desire)
    {
        var color = new RgbColorValue(red, green, blue);

        color.Value().ShouldBe(desire);
    }
}
