using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Mixed;

namespace Sabk.Css.Tests.Base;

public class DeclarationTests
{
    [Fact]
    public void Shorthands_Should_Render_Global_Keywords_And_Var()
    {
        AllDeclarations.Margin.SetVar("gap").ToString().ShouldBe("margin : var(--gap);");
        AllDeclarations.Padding.SetInitial().ToString().ShouldBe("padding : initial;");
        AllDeclarations.Border.SetUnset().ToString().ShouldBe("border : unset;");
        AllDeclarations.BorderTop.SetRevert().ToString().ShouldBe("border-top : revert;");
        AllDeclarations.BorderRadius.SetRevertLayer().ToString().ShouldBe("border-radius : revert-layer;");
        AllDeclarations.Background.SetInherit().ToString().ShouldBe("background : inherit;");
        AllDeclarations.Font.SetVar(new VarValue("font", new SimpleValue("16px Arial"))).ToString().ShouldBe("font : var(--font, 16px Arial);");
    }

    [Fact]
    public void Shorthands_Should_Render_SetNormal()
    {
        AllDeclarations.Font.SetNormal().ToString().ShouldBe("font : normal;");
        AllDeclarations.Margin.SetNormal().ToString().ShouldBe("margin : normal;");
    }

    [Fact]
    public void Padding_SetValue_After_Keyword_Should_Replace_The_Keyword()
    {
        var padding = AllDeclarations.Padding;
        padding.SetInherit();
        padding.SetValue(NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2));
        padding.ToString().ShouldBe("padding : 1px 2px;");
    }

    [Fact]
    public void Font_And_Background_Keyword_Should_Win_Over_Parts_Set_Later()
    {
        var font = AllDeclarations.Font;
        font.SetInherit();
        font.Size.SetValue(NumeralLengthValue.Pixel(16));
        font.ToString().ShouldBe("font : inherit;");

        var background = AllDeclarations.Background;
        background.SetVar("bg");
        background.Color.SetValue(CssColorValues.red);
        background.ToString().ShouldBe("background : var(--bg);");
    }

    [Fact]
    public void Shorthand_SetValue_After_Keyword_Should_Replace_The_Keyword()
    {
        var margin = AllDeclarations.Margin;
        margin.SetVar("gap");
        margin.SetValue(NumeralLengthValue.Pixel(10));
        margin.ToString().ShouldBe("margin : 10px;");

        var border = AllDeclarations.Border;
        border.SetInherit();
        border.SetValue(BorderStyleValues.solid);
        border.ToString().ShouldBe("border : solid;");

        var borderTop = AllDeclarations.BorderTop;
        borderTop.SetVar("line");
        borderTop.SetValue(BorderStyleValues.dashed, new WidthMixedValue(NumeralLengthValue.Pixel(2)), new ColorMixedValue(CssColorValues.red));
        borderTop.ToString().ShouldBe("border-top : dashed 2px red;");

        var radius = AllDeclarations.BorderRadius;
        radius.SetUnset();
        radius.Set(NumeralLengthValue.Pixel(4));
        radius.ToString().ShouldBe("border-radius : 4px;");
    }

    [Fact]
    public void SetUnset_Should_Has_Correct_Output()
    {
        AllDeclarations.Color.SetUnset().ToString().ShouldBe("color : unset;");
    }

    [Fact]
    public void SetRevert_Should_Has_Correct_Output()
    {
        AllDeclarations.Display.SetRevert().ToString().ShouldBe("display : revert;");
    }

    [Fact]
    public void SetRevertLayer_Should_Has_Correct_Output_With_Important()
    {
        AllDeclarations.Width.SetRevertLayer().SetImportant().ToString().ShouldBe("width : revert-layer !important;");
    }

    [Fact]
    public void SetVar_By_Name_Should_Has_Correct_Output()
    {
        AllDeclarations.Display.SetVar("display-mode").ToString().ShouldBe("display : var(--display-mode);");
    }

    [Fact]
    public void SetVar_With_Null_Should_Throw()
    {
        Should.Throw<ArgumentNullException>(() => AllDeclarations.Color.SetVar((VarValue)null!));
    }

    [Fact]
    public void SetVar_With_Fallback_Should_Has_Correct_Output()
    {
        AllDeclarations.Color.SetVar(new VarValue("brand", new RgbColorValue("ff0000"))).ToString().ShouldBe("color : var(--brand, #ff0000);");
    }
}
