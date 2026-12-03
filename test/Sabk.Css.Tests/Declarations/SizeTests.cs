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
}
