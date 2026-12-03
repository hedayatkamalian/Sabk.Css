using Sabk.Css.Declarations.Definitions.Color;

namespace Sabk.Css.Tests.Declarations;

public class ColorTests
{
    [Fact]
    public void Color_Should_Has_Correct_Output()
    {
        var color = new Color();
        color.SetValue(CssColorValues.silver);
        color.ToString().ShouldBe("color : silver;");

        color.SetValue(new RgbColorValue(10, 11, 255));
        color.ToString().ShouldBe("color : #0a0bff;");

        color.SetValue(new RgbColorValue("aabbff"));
        color.ToString().ShouldBe("color : #aabbff;");
    }
}
