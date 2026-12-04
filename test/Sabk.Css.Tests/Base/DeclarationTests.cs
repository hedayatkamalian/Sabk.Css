using Sabk.Css.Base;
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
    public void SetNormal_Should_Has_Correct_Output_On_Properties_That_Accept_Normal()
    {
        AllDeclarations.FontStyle.SetNormal().ToString().ShouldBe("font-style : normal;");
        AllDeclarations.FontVariant.SetNormal().ToString().ShouldBe("font-variant : normal;");
        AllDeclarations.FontWeight.SetNormal().ToString().ShouldBe("font-weight : normal;");
        AllDeclarations.LetterSpacing.SetNormal().ToString().ShouldBe("letter-spacing : normal;");
        AllDeclarations.LineHeight.SetNormal().SetImportant().ToString().ShouldBe("line-height : normal !important;");
        AllDeclarations.WhiteSpace.SetNormal().ToString().ShouldBe("white-space : normal;");
        AllDeclarations.Content.SetNormal().ToString().ShouldBe("content : normal;");
        AllDeclarations.MixBlendMode.SetNormal().ToString().ShouldBe("mix-blend-mode : normal;");
        AllDeclarations.BackgroundBlendMode.SetNormal().ToString().ShouldBe("background-blend-mode : normal;");
        AllDeclarations.AlignItems.SetNormal().ToString().ShouldBe("align-items : normal;");
        AllDeclarations.JustifyItems.SetNormal().ToString().ShouldBe("justify-items : normal;");
        AllDeclarations.JustifyContent.SetNormal().ToString().ShouldBe("justify-content : normal;");
        AllDeclarations.Gap.SetNormal().ToString().ShouldBe("gap : normal;");
    }

    [Fact]
    public void SetValue_After_SetNormal_Should_Replace_It()
    {
        var lineHeight = AllDeclarations.LineHeight;
        lineHeight.SetNormal();
        lineHeight.SetValue(NumeralValue.Make(1.5));
        lineHeight.ToString().ShouldBe("line-height : 1.5;");
    }

    [Fact]
    public void SetNormal_Should_Exist_Only_On_Properties_That_Accept_Normal()
    {
        typeof(Declaration).GetMethod("SetNormal").ShouldBeNull();
        typeof(Margin).GetMethod("SetNormal").ShouldBeNull();
        typeof(Font).GetMethod("SetNormal").ShouldBeNull();
        typeof(Sabk.Css.Base.Interfaces.AcceptInitials).GetMethod("SetNormal").ShouldBeNull();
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

    [Theory]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.AlignItemsValues), "revert")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.AlignItemsValues), "revert__layer")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.AlignItemsValues), "unset")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.JustifyItemsValues), "revert")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.JustifyItemsValues), "revert__layer")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Flexes.JustifyItemsValues), "unset")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.WidthValues), "revert")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.WidthValues), "revert_layer")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.WidthValues), "unset")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.HeightValues), "revert")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.HeightValues), "revert_layer")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Sizes.HeightValues), "unset")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Texts.Aligns.TextAlignValues), "initial")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Texts.Aligns.TextAlignValues), "inherit")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Texts.Directions.TextDirectionValues), "initial")]
    [InlineData(typeof(Sabk.Css.Values.Constants.Texts.Directions.TextDirectionValues), "inherit")]
    [InlineData(typeof(BackgroundAttachmentValues), "initial")]
    [InlineData(typeof(BackgroundAttachmentValues), "inherit")]
    public void Value_Enums_Should_Not_Contain_Css_Wide_Keywords(Type enumType, string keyword)
    {
        Enum.GetNames(enumType).ShouldNotContain(keyword);
    }
}
