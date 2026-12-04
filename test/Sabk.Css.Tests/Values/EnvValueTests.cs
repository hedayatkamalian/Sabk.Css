namespace Sabk.Css.Tests.Values;

public class EnvValueTests
{
    [Theory]
    [InlineData(EnvironmentVariables.safe_area_inset_top, "env(safe-area-inset-top)")]
    [InlineData(EnvironmentVariables.safe_area_inset_right, "env(safe-area-inset-right)")]
    [InlineData(EnvironmentVariables.safe_area_inset_bottom, "env(safe-area-inset-bottom)")]
    [InlineData(EnvironmentVariables.safe_area_inset_left, "env(safe-area-inset-left)")]
    [InlineData(EnvironmentVariables.titlebar_area_x, "env(titlebar-area-x)")]
    [InlineData(EnvironmentVariables.titlebar_area_y, "env(titlebar-area-y)")]
    [InlineData(EnvironmentVariables.titlebar_area_width, "env(titlebar-area-width)")]
    [InlineData(EnvironmentVariables.titlebar_area_height, "env(titlebar-area-height)")]
    [InlineData(EnvironmentVariables.keyboard_inset_top, "env(keyboard-inset-top)")]
    [InlineData(EnvironmentVariables.keyboard_inset_right, "env(keyboard-inset-right)")]
    [InlineData(EnvironmentVariables.keyboard_inset_bottom, "env(keyboard-inset-bottom)")]
    [InlineData(EnvironmentVariables.keyboard_inset_left, "env(keyboard-inset-left)")]
    [InlineData(EnvironmentVariables.keyboard_inset_width, "env(keyboard-inset-width)")]
    [InlineData(EnvironmentVariables.keyboard_inset_height, "env(keyboard-inset-height)")]
    public void EnvValue_With_Variable_Should_Has_Correct_Output(EnvironmentVariables variable, string expected)
    {
        new EnvValue(variable).Value().ShouldBe(expected);
    }

    [Fact]
    public void EnvValue_With_Fallback_Should_Has_Correct_Output()
    {
        new EnvValue(EnvironmentVariables.safe_area_inset_bottom, NumeralLengthValue.Pixel(20)).Value()
            .ShouldBe("env(safe-area-inset-bottom, 20px)");
    }

    [Fact]
    public void EnvValue_With_Name_Should_Has_Correct_Output()
    {
        new EnvValue("  custom-inset  ", new VarValue("gap")).Value().ShouldBe("env(custom-inset, var(--gap))");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1abc")]
    [InlineData("a b")]
    [InlineData("a)b")]
    [InlineData("a;b")]
    public void EnvValue_With_Invalid_Name_Should_Throw(string? name)
    {
        Should.Throw<ArgumentException>(() => new EnvValue(name!));
    }

    [Fact]
    public void EnvValue_With_Undefined_Variable_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new EnvValue((EnvironmentVariables)99)).ParamName.ShouldBe("variable");
    }

    [Fact]
    public void Numeral_Declaration_Should_Accept_EnvValue()
    {
        AllDeclarations.PaddingTop.SetValue(new EnvValue(EnvironmentVariables.safe_area_inset_top, NumeralLengthValue.Pixel(0))).ToString()
            .ShouldBe("padding-top : env(safe-area-inset-top, 0px);");
    }

    [Fact]
    public void Content_Should_Accept_EnvValue()
    {
        AllDeclarations.Content.SetValue(new EnvValue("app-title")).ToString().ShouldBe("content : env(app-title);");
    }

    [Fact]
    public void EnvValue_Should_Work_Inside_Calc()
    {
        MathValue.Calc(new EnvValue(EnvironmentVariables.safe_area_inset_left), MathOperators.add, NumeralLengthValue.Pixel(8)).Value()
            .ShouldBe("calc(env(safe-area-inset-left) + 8px)");
    }
}
