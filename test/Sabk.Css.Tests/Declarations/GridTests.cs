using Sabk.Css.Declarations.Definitions.Grids;
using Sabk.Css.Values.Constants.Grids;

namespace Sabk.Css.Tests.Declarations;

public class GridTests
{
    [Fact]
    public void GridAutoFlow_Should_Has_Correct_Output()
    {
        var gridAutoFlow = new GridAutoFlow();

        gridAutoFlow.SetValue(GridAutoFlowValues.column);
        gridAutoFlow.ToString().ShouldBe("grid-auto-flow : column;");

        gridAutoFlow.SetValue(GridAutoFlowValues.row__dense);
        gridAutoFlow.ToString().ShouldBe("grid-auto-flow : row dense;");

        gridAutoFlow.SetValue(GridAutoFlowValues.column__dense);
        gridAutoFlow.ToString().ShouldBe("grid-auto-flow : column dense;");
    }

    [Fact]
    public void GridLines_Should_Has_Correct_Output()
    {
        var gridRowStart = new GridRowStart();
        gridRowStart.SetValue(2);
        gridRowStart.ToString().ShouldBe("grid-row-start : 2;");

        gridRowStart.SetValue(-1);
        gridRowStart.ToString().ShouldBe("grid-row-start : -1;");

        var gridRowEnd = new GridRowEnd();
        gridRowEnd.SetSpan(3);
        gridRowEnd.ToString().ShouldBe("grid-row-end : span 3;");

        gridRowEnd.SetSpan("footer");
        gridRowEnd.ToString().ShouldBe("grid-row-end : span footer;");

        gridRowEnd.SetSpan(2, "footer");
        gridRowEnd.ToString().ShouldBe("grid-row-end : span 2 footer;");

        var gridColumnStart = new GridColumnStart();
        gridColumnStart.SetValue("main-start");
        gridColumnStart.ToString().ShouldBe("grid-column-start : main-start;");

        gridColumnStart.SetValue(2, "content");
        gridColumnStart.ToString().ShouldBe("grid-column-start : 2 content;");

        var gridColumnEnd = new GridColumnEnd();
        gridColumnEnd.SetAuto();
        gridColumnEnd.ToString().ShouldBe("grid-column-end : auto;");
    }

    [Fact]
    public void GridLines_Invalid_Input_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new GridRowStart().SetValue(0));
        Should.Throw<ArgumentOutOfRangeException>(() => new GridRowEnd().SetSpan(0));
        Should.Throw<ArgumentException>(() => new GridColumnStart().SetValue("span"));
        Should.Throw<ArgumentException>(() => new GridColumnStart().SetValue("auto"));
        Should.Throw<ArgumentException>(() => new GridColumnStart().SetValue("default"));
        Should.Throw<ArgumentException>(() => new GridColumnEnd().SetValue("1abc"));
    }
}
