namespace Sabk.Css.Tests.Declarations;

public class FontTests
{
    [Fact]
    public void Font_Should_Work_Only_With_Single_Declaration()
    {
        var font = new Font();
        font.Family.SetValue(new FontFamilyValue("my_font_name", GenericFontValues.sans_serif));
        var x = font.ToString();
        font.ToString().ShouldBe("font : my_font_name, sans-serif;");
    }

    [Fact]
    public void Font_Should_Have_Correct_Output_With_LineHeight()
    {
        var font = new Font();
        font.Size.SetValue(new NumeralLengthValue(20, LengthUnits.px));
        font.LineHeight.SetValue(new NumeralLengthValue(10, LengthUnits.px));
        font.ToString().ShouldBe("font : 20px/10px;");
    }

    [Fact]
    public void Font_Should_Have_Correct_Output_With_Multiple_Values()
    {
        var font = new Font();
        font.Family.SetValue(new FontFamilyValue(new string[] { "verdana", "xfont" }, GenericFontValues.cursive));
        font.Size.SetValue(new NumeralLengthValue(20, LengthUnits.px));
        font.LineHeight.SetValue(new NumeralLengthValue(10, LengthUnits.px));
        font.ToString().ShouldBe("font : 20px/10px verdana, xfont, cursive;");
    }

    [Fact]
    public void FontSize_Should_Work_With_Font_Size_Type()
    {
        var fontSize = AllDeclarations.FontSize.SetValue(FontSizeValues.small);
        fontSize.ToString().ShouldBe("font-size : small;");
    }

    [Theory]
    [InlineData(11.2f, LengthUnits.pt, "font-size : 11.2pt;")]
    [InlineData(120f, LengthUnits.px, "font-size : 120px;")]
    public void FontSize_Should_Work_With_Font_Size_Length(double value, LengthUnits unit, string desire)
    {
        var fontSize = AllDeclarations.FontSize.SetValue(new NumeralLengthValue(value, unit));
        fontSize.ToString().ShouldBe(desire);
    }


    [Fact]
    public void FontStyle_Should_Work_With_Font_Size_Type()
    {
        var fontStyle = AllDeclarations.FontStyle.SetValue(FontStyleValues.italic);
        fontStyle.ToString().ShouldBe("font-style : italic;");
    }

    [Fact]
    public void FontWeight_Should_Work_With_Font_Size_Type()
    {
        var fontWeight = AllDeclarations.FontWeight.SetValue(FontWeightValues._400);
        fontWeight.ToString().ShouldBe("font-weight : 400;");
    }

    [Fact]
    public void FontVariant_Should_Work_With_Font_Size_Type()
    {
        var fontVariant = AllDeclarations.FontVariant.SetSmallCaps();
        fontVariant.ToString().ShouldBe("font-variant : small-caps;");
    }

    [Fact]
    public void FontFamily_Should_Work_With_Font_Names_Which_Contain_Spaces()
    {
        var fontFamily = AllDeclarations.FontFamily.SetValue("Open Sans Light");
        fontFamily.ToString().ShouldBe("font-family : 'Open Sans Light';");
    }

    [Fact]
    public void FontFamily_Should_Work_With_Multiple_Font_Names_Which_Contain_Spaces()
    {
        var fontFamily = AllDeclarations.FontFamily.SetValue(new FontFamilyValue(new string[] { "Open Sans Light", "Roboto Condensed Bold", "Nazanin" }, GenericFontValues.cursive));
        fontFamily.ToString().ShouldBe("font-family : 'Open Sans Light', 'Roboto Condensed Bold', Nazanin, cursive;");
    }
}
