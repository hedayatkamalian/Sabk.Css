using Sabk.Css.Declarations.Definitions.Paddings;

namespace Sabk.Css.Tests.Declarations;

public class PaddingTests
{
    [Fact]
    public void Padding_Should_Has_Correct_Output()
    {
        var padding = new Padding();
        padding.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        padding.ToString().ShouldBe("padding : 10pt;");

        padding.SetValue(new NumeralLengthValue(10, LengthUnits.pt), new NumeralLengthValue(20, LengthUnits.pt));
        padding.ToString().ShouldBe("padding : 10pt 20pt;");

        padding.SetValue(new PercentValue(10), new PercentValue(20), new PercentValue(30));
        padding.ToString().ShouldBe("padding : 10% 20% 30%;");

        padding.SetValue(new NumeralLengthValue(10, LengthUnits.pt), new NumeralLengthValue(20, LengthUnits.pt), new NumeralLengthValue(30, LengthUnits.pt), new NumeralLengthValue(40, LengthUnits.pt));
        padding.ToString().ShouldBe("padding : 10pt 20pt 30pt 40pt;");
    }

    [Fact]
    public void PaddingBottom_Should_Has_Correct_Output()
    {
        var padding = new PaddingBottom();
        padding.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        padding.ToString().ShouldBe("padding-bottom : 20pt;");
    }

    [Fact]
    public void PaddingLeft_Should_Has_Correct_Output()
    {
        var padding = new PaddingLeft();
        padding.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        padding.ToString().ShouldBe("padding-left : 20pt;");
    }

    [Fact]
    public void PaddingRight_Should_Has_Correct_Output()
    {
        var padding = new PaddingRight();
        padding.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        padding.ToString().ShouldBe("padding-right : 20pt;");
    }

    [Fact]
    public void PaddingTop_Should_Has_Correct_Output()
    {
        var padding = new PaddingTop();
        padding.SetValue(new NumeralLengthValue(20, LengthUnits.pt));
        padding.ToString().ShouldBe("padding-top : 20pt;");
    }

}
