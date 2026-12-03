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

    [Fact]
    public void CustomProperty_Should_Has_Correct_Output()
    {
        AllDeclarations.CustomProperty("main-color").SetValue(new RgbColorValue("ff0000")).ToString().ShouldBe("--main-color : #ff0000;");
    }

    [Fact]
    public void CustomProperty_With_Raw_Value_Should_Has_Correct_Output()
    {
        AllDeclarations.CustomProperty("--gap").SetValue("8px 16px").ToString().ShouldBe("--gap : 8px 16px;");
    }

    [Fact]
    public void CustomProperty_Should_Be_A_New_Instance_On_Every_Call()
    {
        AllDeclarations.CustomProperty("a").ShouldNotBeSameAs(AllDeclarations.CustomProperty("a"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("--")]
    [InlineData("a;b")]
    public void CustomProperty_With_Invalid_Name_Should_Throw(string name)
    {
        Should.Throw<ArgumentException>(() => AllDeclarations.CustomProperty(name));
    }
}
