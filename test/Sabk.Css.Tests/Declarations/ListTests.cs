using Sabk.Css.Declarations.Definitions.Lists;
using Sabk.Css.Values.Constants.Lists;

namespace Sabk.Css.Tests.Declarations;

public class ListTests
{
    [Fact]
    public void ListStyleType_Should_Has_Correct_Output()
    {
        var listStyleType = new ListStyleType();

        listStyleType.SetValue(ListStyleTypeValues.upper_latin);
        listStyleType.ToString().ShouldBe("list-style-type : upper-latin;");
    }


    [Fact]
    public void ListStylePosition_Should_Has_Correct_Output()
    {
        var listStylePosition = new ListStylePosition();

        listStylePosition.SetValue(ListStylePositionValues.outside);
        listStylePosition.ToString().ShouldBe("list-style-position : outside;");
    }

    [Fact]
    public void CounterIncrement_Should_Has_Correct_Output()
    {
        var counterIncrement = new CounterIncrement();

        counterIncrement.SetValue("my-counter-name");
        counterIncrement.ToString().ShouldBe("counter-increment : my-counter-name;");
    }
}
