using Sabk.Css.Declarations.Definitions.Sizes;
using Sabk.Css.Values.Constants.Sizes;

namespace Sabk.Css.Tests.Declarations;

public class SizeTests
{
    [Fact]
    public void Width_Should_Has_Correct_Output()
    {
        var width = new Width();
        width.SetValue(new NumeralLengthValue(100, LengthUnits.pt));
        width.ToString().ShouldBe("width : 100pt;");

        width.SetValue(WidthValues.auto);
        width.ToString().ShouldBe("width : auto;");

        width.SetValue(WidthValues.fit_content);
        width.ToString().ShouldBe("width : fit-content;");
    }

    [Fact]
    public void Height_Should_Has_Correct_Output()
    {
        var height = new Height();
        height.SetValue(new NumeralLengthValue(125, LengthUnits.vw));
        height.ToString().ShouldBe("height : 125vw;");
    }

    [Fact]
    public void BoxSizing_Should_Has_Correct_Output()
    {
        var boxSizing = new BoxSizing();
        boxSizing.SetValue(BoxSizingValues.content_box);
        boxSizing.ToString().ShouldBe("box-sizing : content-box;");
    }


    [Fact]
    public void MaxHeight_Should_Has_Correct_Output()
    {
        var height = new MaxHeight();
        height.SetValue(new NumeralLengthValue(125, LengthUnits.vw));
        height.ToString().ShouldBe("max-height : 125vw;");
    }

    [Fact]
    public void MinHeight_Should_Has_Correct_Output()
    {
        var height = new MinHeight();
        height.SetValue(new NumeralLengthValue(125, LengthUnits.vw));
        height.ToString().ShouldBe("min-height : 125vw;");
    }

    [Fact]
    public void MaxWidth_Should_Has_Correct_Output()
    {
        var width = new MaxWidth();
        width.SetValue(new NumeralLengthValue(100, LengthUnits.pt));
        width.ToString().ShouldBe("max-width : 100pt;");
    }

    [Fact]
    public void MinWidth_Should_Has_Correct_Output()
    {
        var width = new MinWidth();
        width.SetValue(new NumeralLengthValue(100, LengthUnits.pt));
        width.ToString().ShouldBe("min-width : 100pt;");
    }

    [Fact]
    public void AspectRatio_Should_Has_Correct_Output()
    {
        var aspectRatio = new AspectRatio();

        aspectRatio.SetValue(NumeralValue.Make(1.5));
        aspectRatio.ToString().ShouldBe("aspect-ratio : 1.5;");

        aspectRatio.SetValue(NumeralValue.Make(16), NumeralValue.Make(9));
        aspectRatio.ToString().ShouldBe("aspect-ratio : 16 / 9;");

        aspectRatio.SetAuto();
        aspectRatio.ToString().ShouldBe("aspect-ratio : auto;");

        aspectRatio.SetAuto(NumeralValue.Make(4), NumeralValue.Make(3));
        aspectRatio.ToString().ShouldBe("aspect-ratio : auto 4 / 3;");
    }

    [Fact]
    public void AspectRatio_NonPositive_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new AspectRatio().SetValue(NumeralValue.Make(0)));
        Should.Throw<ArgumentOutOfRangeException>(() => new AspectRatio().SetValue(NumeralValue.Make(16), NumeralValue.Make(-9)));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    public void AspectRatio_NonFinite_Should_Throw(double value)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new AspectRatio().SetValue(NumeralValue.Make(value)));
        Should.Throw<ArgumentOutOfRangeException>(() => new AspectRatio().SetAuto(NumeralValue.Make(1), NumeralValue.Make(value)));
    }
}
