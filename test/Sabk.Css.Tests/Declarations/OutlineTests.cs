using Sabk.Css.Declarations.Definitions.Outlines;
using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Constants.Outlines;

namespace Sabk.Css.Tests.Declarations;

public class OutlineTests
{
    [Fact]
    public void OutlineColor_Should_Has_Correct_Output()
    {
        var outlineColor = new OutlineColor();

        outlineColor.SetValue(CssColorValues.red);
        outlineColor.ToString().ShouldBe("outline-color : red;");
    }

    [Fact]
    public void OutlineStyle_Should_Has_Correct_Output()
    {
        var outlineStyle = new OutlineStyle();

        outlineStyle.SetValue(OutlineStyleValues.@double);
        outlineStyle.ToString().ShouldBe("outline-style : double;");

        outlineStyle.SetValue(OutlineStyleValues.auto);
        outlineStyle.ToString().ShouldBe("outline-style : auto;");
    }

    [Fact]
    public void OutlineWidth_Should_Has_Correct_Output()
    {
        var outlineWidth = new OutlineWidth();

        outlineWidth.SetValue(NumeralLengthValue.Pixel(2));
        outlineWidth.ToString().ShouldBe("outline-width : 2px;");

        outlineWidth.SetValue(BorderWidthValues.thick);
        outlineWidth.ToString().ShouldBe("outline-width : thick;");

        outlineWidth.SetValue(MathValue.Calc("1px + 1px"));
        outlineWidth.ToString().ShouldBe("outline-width : calc(1px + 1px);");
    }

    [Fact]
    public void OutlineOffset_Should_Has_Correct_Output()
    {
        var outlineOffset = new OutlineOffset();

        outlineOffset.SetValue(NumeralLengthValue.Pixel(-3));
        outlineOffset.ToString().ShouldBe("outline-offset : -3px;");

        outlineOffset.SetValue(MathValue.Calc("2px * 2"));
        outlineOffset.ToString().ShouldBe("outline-offset : calc(2px * 2);");
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void OutlineWidth_Invalid_Length_Should_Throw(double value)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new OutlineWidth().SetValue(new NumeralLengthValue(value, LengthUnits.px)));
    }
}
