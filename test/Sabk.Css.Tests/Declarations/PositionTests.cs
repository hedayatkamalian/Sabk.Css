using Sabk.Css.Declarations.Definitions.Positions;
using Sabk.Css.Values.Constants.Positions;

namespace Sabk.Css.Tests.Declarations;

public class PositionTests
{
    [Fact]
    public void Position_Should_Has_Correct_Output()
    {
        var position = new Position();
        position.SetValue(PositionValues.@static);
        position.ToString().ShouldBe("position : static;");
    }

    [Fact]
    public void Bottom_Should_Has_Correct_Output()
    {
        var position = new Bottom();
        position.SetValue(new NumeralLengthValue(25, LengthUnits.pt));
        position.ToString().ShouldBe("bottom : 25pt;");
    }

    [Fact]
    public void Left_Should_Has_Correct_Output()
    {
        var position = new Left();
        position.SetValue(new NumeralLengthValue(15, LengthUnits.pt));
        position.ToString().ShouldBe("left : 15pt;");
    }

    [Fact]
    public void Right_Should_Has_Correct_Output()
    {
        var position = new Right();
        position.SetValue(new NumeralLengthValue(5, LengthUnits.px));
        position.ToString().ShouldBe("right : 5px;");
    }

    [Fact]
    public void Top_Should_Has_Correct_Output()
    {
        var position = new Top();
        position.SetValue(new NumeralLengthValue(17.5f, LengthUnits.pt));
        position.ToString().ShouldBe("top : 17.5pt;");
    }

    [Fact]
    public void VerticalAlign_Should_Has_Correct_Output()
    {
        var position = new VerticalAlign();

        position.SetValue(new NumeralLengthValue(17.5f, LengthUnits.pt));
        position.ToString().ShouldBe("vertical-align : 17.5pt;");

        position.SetValue(VerticalAlignValues.text_top);
        position.ToString().ShouldBe("vertical-align : text-top;");
    }
}
