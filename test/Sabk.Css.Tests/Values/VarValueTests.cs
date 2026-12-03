namespace Sabk.Css.Tests.Values;

public class VarValueTests
{
    [Theory]
    [InlineData("--spacing", "var(--spacing)")]
    [InlineData("spacing", "var(--spacing)")]
    [InlineData("  spacing  ", "var(--spacing)")]
    public void VarValue_Should_Normalize_Name(string name, string expected)
    {
        new VarValue(name).Value().ShouldBe(expected);
    }

    [Fact]
    public void VarValue_With_Value_Fallback_Should_Has_Correct_Output()
    {
        new VarValue("spacing", NumeralLengthValue.Pixel(4)).Value().ShouldBe("var(--spacing, 4px)");
    }

    [Fact]
    public void VarValue_With_String_Fallback_Should_Has_Correct_Output()
    {
        new VarValue("font", new SimpleValue("Arial, sans-serif")).Value().ShouldBe("var(--font, Arial, sans-serif)");
    }

    [Fact]
    public void VarValue_With_Empty_Fallback_Should_Keep_The_Comma()
    {
        new VarValue("gap", new SimpleValue("")).Value().ShouldBe("var(--gap, )");
    }

    [Fact]
    public void VarValue_With_Null_Fallback_Should_Has_No_Fallback()
    {
        new VarValue("gap", null).Value().ShouldBe("var(--gap)");
    }

    [Fact]
    public void VarValue_With_Nested_Fallback_Should_Has_Correct_Output()
    {
        new VarValue("a", new VarValue("b")).Value().ShouldBe("var(--a, var(--b))");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("--")]
    [InlineData("a b")]
    [InlineData("a;b")]
    [InlineData("a}b")]
    [InlineData("a)b")]
    public void VarValue_With_Invalid_Name_Should_Throw(string name)
    {
        Should.Throw<ArgumentException>(() => new VarValue(name));
    }
}
