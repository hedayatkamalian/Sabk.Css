using Sabk.Css.Declarations.Definitions.Margins;

namespace Sabk.Css.Tests.Declarations;

public class MarginTests
{
    [Fact]
    public void Margin_Should_Has_Correct_Output()
    {
        var margin = new Margin();
        margin.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        margin.ToString().ShouldBe("margin : 10pt;");

        margin.SetValue(new NumeralLengthValue(10, LengthUnits.pt), new NumeralLengthValue(20, LengthUnits.pt));
        margin.ToString().ShouldBe("margin : 10pt 20pt;");

        margin.SetValue(new PercentValue(10), new PercentValue(20), new PercentValue(30));
        margin.ToString().ShouldBe("margin : 10% 20% 30%;");

        margin.SetValue(new NumeralLengthValue(10, LengthUnits.pt), new NumeralLengthValue(20, LengthUnits.pt), new NumeralLengthValue(30, LengthUnits.pt), new NumeralLengthValue(40, LengthUnits.pt));
        margin.ToString().ShouldBe("margin : 10pt 20pt 30pt 40pt;");
    }

    [Fact]
    public void MarginBottom_Should_Has_Correct_Output()
    {
        var margin = new MarginBottom();
        margin.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        margin.ToString().ShouldBe("margin-bottom : 20pt;");
    }

    [Fact]
    public void MarginLeft_Should_Has_Correct_Output()
    {
        var margin = new MarginLeft();
        margin.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        margin.ToString().ShouldBe("margin-left : 20pt;");
    }

    [Fact]
    public void MarginRight_Should_Has_Correct_Output()
    {
        var margin = new MarginRight();
        margin.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        margin.ToString().ShouldBe("margin-right : 20pt;");
    }

    [Fact]
    public void MarginTop_Should_Has_Correct_Output()
    {
        var margin = new MarginTop();
        margin.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        margin.ToString().ShouldBe("margin-top : 20pt;");
    }

}
