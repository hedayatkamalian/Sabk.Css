using Sabk.Css.Declarations.Definitions.Color;

namespace Sabk.Css.Tests.Declarations;

public class GeneralTests
{
    [Fact]
    public void Declaration_Should_Has_Correct_Output_With_Important()
    {
        var color = new Color();
        color.SetValue(CssColorValues.silver);
        color.SetImportant();
        color.ToString().ShouldBe("color : silver !important;");
    }
}
