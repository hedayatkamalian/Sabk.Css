namespace Sabk.Css.Tests.Values;

public class AttrValueTests
{
    [Fact]
    public void AttrValue_Should_Has_Correct_Output()
    {
        new AttrValue("data-label").Value().ShouldBe("attr(data-label)");
        new AttrValue("  title  ", new SimpleValue("\"none\"", false)).Value().ShouldBe("attr(title, \"none\")");
    }

    [Fact]
    public void AttrValue_RawString_Should_Has_Correct_Output()
    {
        AttrValue.RawString("data-name").Value().ShouldBe("attr(data-name raw-string)");
        AttrValue.RawString("data-name", new SimpleValue("\"\"", false)).Value().ShouldBe("attr(data-name raw-string, \"\")");
    }

    [Theory]
    [InlineData(AttrSyntaxTypes.angle, "attr(data-x type(<angle>))")]
    [InlineData(AttrSyntaxTypes.color, "attr(data-x type(<color>))")]
    [InlineData(AttrSyntaxTypes.custom_ident, "attr(data-x type(<custom-ident>))")]
    [InlineData(AttrSyntaxTypes.image, "attr(data-x type(<image>))")]
    [InlineData(AttrSyntaxTypes.integer, "attr(data-x type(<integer>))")]
    [InlineData(AttrSyntaxTypes.length, "attr(data-x type(<length>))")]
    [InlineData(AttrSyntaxTypes.length_percentage, "attr(data-x type(<length-percentage>))")]
    [InlineData(AttrSyntaxTypes.number, "attr(data-x type(<number>))")]
    [InlineData(AttrSyntaxTypes.percentage, "attr(data-x type(<percentage>))")]
    [InlineData(AttrSyntaxTypes.resolution, "attr(data-x type(<resolution>))")]
    [InlineData(AttrSyntaxTypes.@string, "attr(data-x type(<string>))")]
    [InlineData(AttrSyntaxTypes.time, "attr(data-x type(<time>))")]
    [InlineData(AttrSyntaxTypes.transform_function, "attr(data-x type(<transform-function>))")]
    public void AttrValue_Type_Should_Has_Correct_Output(AttrSyntaxTypes syntax, string expected)
    {
        AttrValue.Type("data-x", syntax).Value().ShouldBe(expected);
    }

    [Fact]
    public void AttrValue_Type_With_Fallback_Should_Has_Correct_Output()
    {
        AttrValue.Type("data-size", AttrSyntaxTypes.length, NumeralLengthValue.Pixel(0)).Value()
            .ShouldBe("attr(data-size type(<length>), 0px)");
    }

    [Fact]
    public void AttrValue_Unit_Should_Has_Correct_Output()
    {
        AttrValue.Unit("data-width", LengthUnits.px).Value().ShouldBe("attr(data-width px)");
        AttrValue.Unit("data-width", LengthUnits.rem, NumeralLengthValue.Rem(1)).Value().ShouldBe("attr(data-width rem, 1rem)");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1abc")]
    [InlineData("a b")]
    [InlineData("a)b")]
    [InlineData("a,b")]
    public void AttrValue_With_Invalid_Name_Should_Throw(string? name)
    {
        Should.Throw<ArgumentException>(() => new AttrValue(name!));
        Should.Throw<ArgumentException>(() => AttrValue.RawString(name!));
        Should.Throw<ArgumentException>(() => AttrValue.Type(name!, AttrSyntaxTypes.length));
        Should.Throw<ArgumentException>(() => AttrValue.Unit(name!, LengthUnits.px));
    }

    [Fact]
    public void AttrValue_With_Undefined_Enum_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => AttrValue.Type("data-x", (AttrSyntaxTypes)99));
        Should.Throw<ArgumentOutOfRangeException>(() => AttrValue.Unit("data-x", (LengthUnits)99));
    }

    [Fact]
    public void Content_Should_Accept_AttrValue()
    {
        AllDeclarations.Content.SetValue(new AttrValue("data-label")).ToString().ShouldBe("content : attr(data-label);");
    }

    [Fact]
    public void Numeral_Declaration_Should_Accept_AttrValue()
    {
        AllDeclarations.Width.SetValue(AttrValue.Unit("data-width", LengthUnits.px, NumeralLengthValue.Pixel(100))).ToString()
            .ShouldBe("width : attr(data-width px, 100px);");
    }
}
