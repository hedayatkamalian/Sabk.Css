using Sabk.Css.Declarations.Definitions.Flexes;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Tests.Declarations;

public class FlexTests
{
    [Fact]
    public void JustifyContent_Should_Has_Correct_Output()
    {
        var justifyContent = new JustifyContent();
        justifyContent.SetValue(JustifyContentValues.space_between);

        justifyContent.ToString().ShouldBe("justify-content : space-between;");
    }

    [Fact]
    public void JustifyItems_Should_Has_Correct_Output()
    {
        var justifyItems = new JustifyItems();

        justifyItems.SetValue(JustifyItemsValues.flex_end);
        justifyItems.ToString().ShouldBe("justify-items : flex-end;");

        justifyItems.SetValue(JustifyItemsValues.first__baseline);
        justifyItems.ToString().ShouldBe("justify-items : first baseline;");
    }

    [Fact]
    public void AlignItems_Should_Has_Correct_Output()
    {
        var alignItems = new AlignItems();

        alignItems.SetValue(AlignItemsValues.flex_end);
        alignItems.ToString().ShouldBe("align-items : flex-end;");

        alignItems.SetValue(AlignItemsValues.first__baseline);
        alignItems.ToString().ShouldBe("align-items : first baseline;");
    }

    [Fact]
    public void FlexWrap_Should_Has_Correct_Output()
    {
        var flexWrap = new FlexWrap();

        flexWrap.SetValue(FlexWrapValues.wrap_reverse);
        flexWrap.ToString().ShouldBe("flex-wrap : wrap-reverse;");
    }

    [Fact]
    public void FlexDirection_Should_Has_Correct_Output()
    {
        var flexDirection = new FlexDirection();

        flexDirection.SetValue(FlexDirectionValues.row_reverse);
        flexDirection.ToString().ShouldBe("flex-direction : row-reverse;");
    }
}
