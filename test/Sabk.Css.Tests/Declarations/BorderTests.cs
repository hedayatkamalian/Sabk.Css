using Sabk.Css.Declarations.Definitions.Borders.Bottoms;
using Sabk.Css.Declarations.Definitions.Borders.Lefts;
using Sabk.Css.Declarations.Definitions.Borders.Rights;
using Sabk.Css.Declarations.Definitions.Borders.Tops;
using Sabk.Css.Declarations.Shorthands.Borders;
using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Mixed;

namespace Sabk.Css.Tests.Declarations;

public class BorderTests
{
    [Fact]
    public void Border_Should_Has_Correct_Output_With_Single_Parameter()
    {
        var border = new Border();
        border.SetValue(BorderStyleValues.ridge);
        border.ToString().ShouldBe("border : ridge;");
    }

    [Fact]
    public void Border_Should_Has_Correct_Output_With_Two_Parameters()
    {
        var border = new Border();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)));
        border.ToString().ShouldBe("border : ridge 10px;");

        border = new Border();
        border.SetValue(BorderStyleValues.ridge, new ColorMixedValue(CssColorValues.aqua));
        border.ToString().ShouldBe("border : ridge aqua;");
    }

    [Fact]
    public void Border_Should_Has_Correct_Output_With_Three_Parameters()
    {
        var border = new Border();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)), new ColorMixedValue(new RgbColorValue("aabbcc")));
        border.ToString().ShouldBe("border : ridge 10px #aabbcc;");
    }

    [Fact]
    public void BorderTop_Should_Has_Correct_Output_With_Single_Parameter()
    {
        var border = new BorderTop();
        border.SetValue(BorderStyleValues.ridge);
        border.ToString().ShouldBe("border-top : ridge;");
    }

    [Fact]
    public void BorderTop_Should_Has_Correct_Output_With_Two_Parameters()
    {
        var border = new BorderTop();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)));
        border.ToString().ShouldBe("border-top : ridge 10px;");

        border = new BorderTop();
        border.SetValue(BorderStyleValues.ridge, new ColorMixedValue(CssColorValues.aqua));
        border.ToString().ShouldBe("border-top : ridge aqua;");
    }

    [Fact]
    public void BorderTop_Should_Has_Correct_Output_With_Three_Parameters()
    {
        var border = new BorderTop();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)), new ColorMixedValue(new RgbColorValue("aabbcc")));
        border.ToString().ShouldBe("border-top : ridge 10px #aabbcc;");
    }

    [Fact]
    public void BorderBottom_Should_Has_Correct_Output_With_Single_Parameter()
    {
        var border = new BorderBottom();
        border.SetValue(BorderStyleValues.ridge);
        border.ToString().ShouldBe("border-bottom : ridge;");
    }

    [Fact]
    public void BorderBottom_Should_Has_Correct_Output_With_Two_Parameters()
    {
        var border = new BorderBottom();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)));
        border.ToString().ShouldBe("border-bottom : ridge 10px;");

        border = new BorderBottom();
        border.SetValue(BorderStyleValues.ridge, new ColorMixedValue(CssColorValues.aqua));
        border.ToString().ShouldBe("border-bottom : ridge aqua;");
    }

    [Fact]
    public void BorderBottom_Should_Has_Correct_Output_With_Three_Parameters()
    {
        var border = new BorderBottom();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)), new ColorMixedValue(new RgbColorValue("aabbcc")));
        border.ToString().ShouldBe("border-bottom : ridge 10px #aabbcc;");
    }

    [Fact]
    public void BorderLeft_Should_Has_Correct_Output_With_Single_Parameter()
    {
        var border = new BorderLeft();
        border.SetValue(BorderStyleValues.ridge);
        border.ToString().ShouldBe("border-left : ridge;");
    }

    [Fact]
    public void BorderLeft_Should_Has_Correct_Output_With_Two_Parameters()
    {
        var border = new BorderLeft();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)));
        border.ToString().ShouldBe("border-left : ridge 10px;");

        border = new BorderLeft();
        border.SetValue(BorderStyleValues.ridge, new ColorMixedValue(CssColorValues.aqua));
        border.ToString().ShouldBe("border-left : ridge aqua;");
    }

    [Fact]
    public void BorderLeft_Should_Has_Correct_Output_With_Three_Parameters()
    {
        var border = new BorderLeft();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)), new ColorMixedValue(new RgbColorValue("aabbcc")));
        border.ToString().ShouldBe("border-left : ridge 10px #aabbcc;");
    }

    [Fact]
    public void BorderRight_Should_Has_Correct_Output_With_Single_Parameter()
    {
        var border = new BorderRight();
        border.SetValue(BorderStyleValues.ridge);
        border.ToString().ShouldBe("border-right : ridge;");
    }

    [Fact]
    public void BorderRight_Should_Has_Correct_Output_With_Two_Parameters()
    {
        var border = new BorderRight();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)));
        border.ToString().ShouldBe("border-right : ridge 10px;");

        border = new BorderRight();
        border.SetValue(BorderStyleValues.ridge, new ColorMixedValue(CssColorValues.aqua));
        border.ToString().ShouldBe("border-right : ridge aqua;");
    }

    [Fact]
    public void BorderRight_Should_Has_Correct_Output_With_Three_Parameters()
    {
        var border = new BorderRight();
        border.SetValue(BorderStyleValues.ridge, new WidthMixedValue(NumeralLengthValue.Pixel(10)), new ColorMixedValue(new RgbColorValue("aabbcc")));
        border.ToString().ShouldBe("border-right : ridge 10px #aabbcc;");
    }


    [Fact]
    public void BorderColor_Should_Has_Correct_Output_With_Single_Color()
    {
        var borderColor1 = new BorderColor().SetValue(new ColorMixedValue(CssColorValues.orange));
        borderColor1.ToString().ShouldBe("border-color : orange;");

        var borderColor2 = new BorderColor().SetValue(new ColorMixedValue(new RgbColorValue("#aabbcc")));
        borderColor2.ToString().ShouldBe("border-color : #aabbcc;");
    }

    [Fact]
    public void BorderColor_Should_Has_Correct_Output_With_Double_Color()
    {
        var colors = new ColorMixedValue[]
        {
            new ColorMixedValue(CssColorValues.red),
            new ColorMixedValue(new RgbColorValue("#aabbcc"))
        };

        var borderColor1 = new BorderColor().SetValue(colors);
        borderColor1.ToString().ShouldBe("border-color : red #aabbcc;");
    }

    [Fact]
    public void BorderStyle_Should_Has_Correct_Output_With_Single_Style()
    {
        var borderStyle1 = new BorderStyle().SetValue(BorderStyleValues.solid);
        borderStyle1.ToString().ShouldBe("border-style : solid;");

    }

    [Fact]
    public void BorderStyle_Should_Has_Correct_Output_With_Double_Color()
    {
        var styles = new BorderStyleValues[]
        {
            BorderStyleValues.ridge,
            BorderStyleValues.dotted,
        };

        var borderStyle = new BorderStyle().SetValue(styles);
        borderStyle.ToString().ShouldBe("border-style : ridge dotted;");

    }

    [Fact]
    public void BorderWidth_Should_Has_Correct_Output_With_Single_Width()
    {
        var borderWidth = new BorderWidth().SetValue(new WidthMixedValue(BorderWidthValues.medium));
        borderWidth.ToString().ShouldBe("border-width : medium;");

    }

    [Fact]
    public void BorderWidth_Should_Has_Correct_Output_With_Multiple_Width()
    {
        var widths = new WidthMixedValue[]
        {
            new WidthMixedValue( BorderWidthValues.thin),
            new WidthMixedValue(new NumeralLengthValue(20,LengthUnits.px)),
            new WidthMixedValue( BorderWidthValues.thick),

        };

        var borderWidth = new BorderWidth().SetValue(widths);
        borderWidth.ToString().ShouldBe("border-width : thin 20px thick;");
    }



    [Fact]
    public void BorderTopColor_Should_Has_Correct_Output()
    {
        var borderTop = new BorderTopColor();
        borderTop.SetValue(CssColorValues.purple);
        borderTop.ToString().ShouldBe("border-top-color : purple;");
    }

    [Fact]
    public void BorderLeftColor_Should_Has_Correct_Output()
    {
        var borderLeft = new BorderLeftColor();
        borderLeft.SetValue(CssColorValues.purple);
        borderLeft.ToString().ShouldBe("border-left-color : purple;");
    }

    [Fact]
    public void BorderBottomColor_Should_Has_Correct_Output()
    {
        var borderBottom = new BorderBottomColor();
        borderBottom.SetValue(CssColorValues.purple);
        borderBottom.ToString().ShouldBe("border-bottom-color : purple;");
    }

    [Fact]
    public void BorderRightColor_Should_Has_Correct_Output()
    {
        var borderRight = new BorderRightColor();
        borderRight.SetValue(CssColorValues.purple);
        borderRight.ToString().ShouldBe("border-right-color : purple;");
    }

    [Fact]
    public void BorderTopWidth_Should_Has_Correct_Output()
    {
        var borderTop = new BorderTopWidth();
        borderTop.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        borderTop.ToString().ShouldBe("border-top-width : 10pt;");
    }

    [Fact]
    public void BorderBottomWidth_Should_Has_Correct_Output()
    {
        var borderBottom = new BorderBottomWidth();
        borderBottom.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        borderBottom.ToString().ShouldBe("border-bottom-width : 10pt;");
    }

    [Fact]
    public void BorderLeftWidth_Should_Has_Correct_Output()
    {
        var borderLeft = new BorderLeftWidth();
        borderLeft.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        borderLeft.ToString().ShouldBe("border-left-width : 10pt;");
    }

    [Fact]
    public void BorderRightWidth_Should_Has_Correct_Output()
    {
        var borderRight = new BorderRightWidth();
        borderRight.SetValue(new NumeralLengthValue(10, LengthUnits.pt));
        borderRight.ToString().ShouldBe("border-right-width : 10pt;");
    }

    [Fact]
    public void BorderTopStyle_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderTopStyle();
        borderStyle.SetValue(BorderStyleValues.dotted);
        borderStyle.ToString().ShouldBe("border-top-style : dotted;");
    }

    [Fact]
    public void BorderLeftStyle_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderLeftStyle();
        borderStyle.SetValue(BorderStyleValues.dotted);
        borderStyle.ToString().ShouldBe("border-left-style : dotted;");
    }

    [Fact]
    public void BorderBottomStyle_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderBottomStyle();
        borderStyle.SetValue(BorderStyleValues.dotted);
        borderStyle.ToString().ShouldBe("border-bottom-style : dotted;");
    }

    [Fact]
    public void BorderRightStyle_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderRightStyle();
        borderStyle.SetValue(BorderStyleValues.dotted);
        borderStyle.ToString().ShouldBe("border-right-style : dotted;");
    }


    [Fact]
    public void BorderTopRightRadius_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderTopRightRadius();
        borderStyle.SetValue(NumeralLengthValue.Pixel(10));
        borderStyle.ToString().ShouldBe("border-top-right-radius : 10px;");

        borderStyle.SetValue(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px));
        borderStyle.ToString().ShouldBe("border-top-right-radius : 10px 20px;");
    }

    [Fact]
    public void BorderTopLeftRadius_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderTopLeftRadius();
        borderStyle.SetValue(NumeralLengthValue.Pixel(10));
        borderStyle.ToString().ShouldBe("border-top-left-radius : 10px;");

        borderStyle.SetValue(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px));
        borderStyle.ToString().ShouldBe("border-top-left-radius : 10px 20px;");
    }

    [Fact]
    public void BorderBottomRightRadius_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderBottomRightRadius();
        borderStyle.SetValue(NumeralLengthValue.Pixel(10));
        borderStyle.ToString().ShouldBe("border-bottom-right-radius : 10px;");

        borderStyle.SetValue(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px));
        borderStyle.ToString().ShouldBe("border-bottom-right-radius : 10px 20px;");
    }

    [Fact]
    public void BorderBottomLeftRadius_Should_Has_Correct_Output()
    {
        var borderStyle = new BorderBottomLeftRadius();
        borderStyle.SetValue(NumeralLengthValue.Pixel(10));
        borderStyle.ToString().ShouldBe("border-bottom-left-radius : 10px;");

        borderStyle.SetValue(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px));
        borderStyle.ToString().ShouldBe("border-bottom-left-radius : 10px 20px;");
    }

    [Fact]
    public void BorderRadius_Should_Has_Correct_Output()
    {
        var borderRadius = new BorderRadius();
        borderRadius.Set(NumeralLengthValue.Pixel(10));
        borderRadius.ToString().ShouldBe("border-radius : 10px;");

        borderRadius.Set(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px));
        borderRadius.ToString().ShouldBe("border-radius : 10px 20px;");

        borderRadius.Set(new PercentValue(10), new PercentValue(20), new PercentValue(30));
        borderRadius.ToString().ShouldBe("border-radius : 10% 20% 30%;");

        borderRadius.Set(NumeralLengthValue.Pixel(10), new NumeralLengthValue(20, LengthUnits.px), new NumeralLengthValue(30, LengthUnits.px), new NumeralLengthValue(40, LengthUnits.px));
        borderRadius.ToString().ShouldBe("border-radius : 10px 20px 30px 40px;");

    }

    [Fact]
    public void BorderRadius_With_Two_Percent_Values_Should_Keep_Order()
    {
        AllDeclarations.BorderRadius.Set(PercentValue.Make(10), PercentValue.Make(20)).ToString()
            .ShouldBe("border-radius : 10% 20%;");
    }


}
