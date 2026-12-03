using Sabk.Css.Values.Types;
using Shouldly;

namespace Sabk.Css.Tests.Values;

public class ColorValueTest
{
    [Theory]
    [InlineData("ff0022", "#ff0022")]
    [InlineData("#99aa22", "#99aa22")]
    [InlineData("fff", "#fff")]
    [InlineData("#f0a8", "#f0a8")]
    [InlineData("#99aa", "#99aa")]
    [InlineData("#ff000080", "#ff000080")]
    public void Should_Accept_Rgb_Hex_String(string input, string desire)
    {
        var color = new RgbColorValue(input);

        color.Value().ShouldBe(desire);
    }

    [Theory]
    [InlineData("ff00xx", "#ff00xx invalid !")]
    [InlineData("#99aaa", "#99aaa invalid !")]
    [InlineData("#99aaaaa", "#99aaaaa invalid !")]
    [InlineData("#ff", "#ff invalid !")]
    [InlineData("fff\n", "#fff\n invalid !")]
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

    [Fact]
    public void Should_Accept_Rgb_With_Alpha_As_byte()
    {
        new RgbColorValue(255, 0, 10, 128).Value().ShouldBe("#ff000a80");
    }

    [Fact]
    public void Modern_Color_Functions_Should_Has_Correct_Output()
    {
        new FunctionValue<ColorFunctions>(ColorFunctions.oklch, "70% 0.1 200").Value().ShouldBe("oklch(70% 0.1 200)");
        new FunctionValue<ColorFunctions>(ColorFunctions.light_dark, "white", "black").Value().ShouldBe("light-dark(white, black)");
        AllDeclarations.Color.SetValue(new FunctionValue<ColorFunctions>(ColorFunctions.color_mix, "in srgb", "red 40%", "blue")).ToString()
            .ShouldBe("color : color-mix(in srgb, red 40%, blue);");
    }

    [Fact]
    public void Currentcolor_And_Transparent_Should_Has_Correct_Output()
    {
        AllDeclarations.BorderTopColor.SetValue(CssColorValues.currentcolor).ToString().ShouldBe("border-top-color : currentcolor;");
        AllDeclarations.Color.SetValue(CssColorValues.transparent).ToString().ShouldBe("color : transparent;");
    }
}
