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

    [Theory]
    [InlineData(GenericFontValues.system_ui, "font-family : Vazirmatn, system-ui;")]
    [InlineData(GenericFontValues.ui_serif, "font-family : Vazirmatn, ui-serif;")]
    [InlineData(GenericFontValues.ui_sans_serif, "font-family : Vazirmatn, ui-sans-serif;")]
    [InlineData(GenericFontValues.ui_monospace, "font-family : Vazirmatn, ui-monospace;")]
    [InlineData(GenericFontValues.ui_rounded, "font-family : Vazirmatn, ui-rounded;")]
    [InlineData(GenericFontValues.math, "font-family : Vazirmatn, math;")]
    [InlineData(GenericFontValues.emoji, "font-family : Vazirmatn, emoji;")]
    [InlineData(GenericFontValues.fangsong, "font-family : Vazirmatn, fangsong;")]
    public void FontFamily_New_Generic_Families_Should_Has_Correct_Output(GenericFontValues generic, string expected)
    {
        AllDeclarations.FontFamily.SetValue(new FontFamilyValue("Vazirmatn", generic)).ToString().ShouldBe(expected);
    }

    [Theory]
    [InlineData(1, "font-weight : 1;")]
    [InlineData(450, "font-weight : 450;")]
    [InlineData(1000, "font-weight : 1000;")]
    public void FontWeight_Number_Should_Has_Correct_Output(double weight, string expected)
    {
        AllDeclarations.FontWeight.SetValue(NumeralValue.Make(weight)).ToString().ShouldBe(expected);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.5)]
    [InlineData(1000.5)]
    [InlineData(-100)]
    [InlineData(double.NaN)]
    public void FontWeight_Number_Out_Of_Range_Should_Throw(double weight)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => AllDeclarations.FontWeight.SetValue(NumeralValue.Make(weight)));
    }

    [Fact]
    public void FontWeight_Null_Number_Should_Throw()
    {
        Should.Throw<ArgumentNullException>(() => AllDeclarations.FontWeight.SetValue((NumeralValue)null!));
    }

    [Fact]
    public void FontStyle_Oblique_With_Angle_Should_Has_Correct_Output()
    {
        AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(14)).ToString().ShouldBe("font-style : oblique 14deg;");
        AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(-90)).ToString().ShouldBe("font-style : oblique -90deg;");
        AllDeclarations.FontStyle.SetOblique(AngleValue.Turn(0.25)).ToString().ShouldBe("font-style : oblique 0.25turn;");
    }

    [Fact]
    public void FontStyle_Oblique_At_Boundary_In_Other_Units_Should_Not_Throw()
    {
        Should.NotThrow(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Rad(Math.PI / 2)));
        Should.NotThrow(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Rad(-Math.PI / 2)));
        Should.NotThrow(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Grad(100)));
        Should.NotThrow(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Grad(-100)));
        Should.NotThrow(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Turn(-0.25)));
    }

    [Fact]
    public void FontStyle_Oblique_Out_Of_Range_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(91)));
        Should.Throw<ArgumentOutOfRangeException>(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Rad(2)));
        Should.Throw<ArgumentOutOfRangeException>(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Grad(-101)));
        Should.Throw<ArgumentOutOfRangeException>(() => AllDeclarations.FontStyle.SetOblique(AngleValue.Turn(0.5)));
        Should.Throw<ArgumentNullException>(() => AllDeclarations.FontStyle.SetOblique(null!));
    }
}
