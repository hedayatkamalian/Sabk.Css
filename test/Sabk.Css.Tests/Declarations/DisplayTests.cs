using Sabk.Css.Declarations.Definitions.Display;
using Sabk.Css.Declarations.Definitions.Positions;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Tests.Declarations;

public class DisplayTests
{
    [Fact]
    public void Display_Should_Has_Correct_Output()
    {
        var display = new Display();

        display.SetValue(DisplayValues.flex);
        display.ToString().ShouldBe("display : flex;");

        display.SetValue(DisplayValues.table_column_group);
        display.ToString().ShouldBe("display : table-column-group;");
    }

    [Fact]
    public void Transform_Should_Has_Correct_Output()
    {
        var transform = new Transform();

        transform.SetValue(new FunctionValue<TransformFunctions>(TransformFunctions.scaleX, 2.2));
        transform.ToString().ShouldBe("transform : scaleX(2.2);");

        transform.SetValue(new FunctionValue<TransformFunctions>(TransformFunctions.rotate3d, 10, 20, 30));
        transform.ToString().ShouldBe("transform : rotate3d(10, 20, 30);");

    }

    [Fact]
    public void WebkitTransform_Should_Has_Correct_Output()
    {
        var transform = new WebkitTransform();

        transform.SetValue(new FunctionValue<TransformFunctions>(TransformFunctions.scaleX, 2.2));
        transform.ToString().ShouldBe("-webkit-transform : scaleX(2.2);");

        transform.SetValue(new FunctionValue<TransformFunctions>(TransformFunctions.rotate3d, 10, 20, 30));
        transform.ToString().ShouldBe("-webkit-transform : rotate3d(10, 20, 30);");

    }

    [Fact]
    public void Overflow_Should_Has_Correct_Output()
    {
        var overflow = new Overflow();

        overflow.SetValue(OverflowValues.hidden);
        overflow.ToString().ShouldBe("overflow : hidden;");
    }

    [Fact]
    public void OverflowX_Should_Has_Correct_Output()
    {
        var overflow = new OverflowX();

        overflow.SetValue(OverflowValues.scroll);
        overflow.ToString().ShouldBe("overflow-x : scroll;");
    }

    [Fact]
    public void OverflowY_Should_Has_Correct_Output()
    {
        var overflow = new OverflowY();

        overflow.SetValue(OverflowValues.scroll);
        overflow.ToString().ShouldBe("overflow-y : scroll;");
    }

    [Fact]
    public void Opacity_Should_Has_Correct_Output()
    {
        var opacity = new Opacity();

        opacity.SetValue(new NumeralValue(0.75f));
        opacity.ToString().ShouldBe("opacity : 0.75;");
    }

    [Fact]
    public void Content_Should_Has_Correct_Output()
    {
        var content = new Content();

        content.SetValue("hello");
        content.ToString().ShouldBe("content : \"hello\";");

        content.SetValue("hello", string.Empty);
        content.ToString().ShouldBe("content : hello;");

        content.SetValue(new FunctionValue<ContentFunctions>(ContentFunctions.attr, "hr"));
        content.ToString().ShouldBe("content : attr(hr);");

        content.SetValue(ContentValues.open_quote);
        content.ToString().ShouldBe("content : open-quote;");
    }


    [Fact]
    public void ZIndex_Should_Has_Correct_Output()
    {
        var zIndex = new ZIndex();

        zIndex.SetValue(new NumeralValue(2));
        zIndex.ToString().ShouldBe("z-index : 2;");

        zIndex.SetValue(new NumeralValue(-4));
        zIndex.ToString().ShouldBe("z-index : -4;");

        AllDeclarations.ZIndex.SetValue(NumeralValue.Make(10)).ToString().ShouldBe("z-index : 10;");

    }

    [Fact]
    public void MixBlendMode_Should_Has_Correct_Output()
    {
        var blendMode = new MixBlendMode();

        blendMode.SetValue(MixBlendModeValues.color_burn);
        blendMode.ToString().ShouldBe("mix-blend-mode : color-burn;");
    }

    [Fact]
    public void Visibility_Should_Has_Correct_Output()
    {
        var visibility = new Visibility();

        visibility.SetValue(VisibilityValues.hidden);
        visibility.ToString().ShouldBe("visibility : hidden;");

        visibility.SetValue(VisibilityValues.collapse);
        visibility.ToString().ShouldBe("visibility : collapse;");
    }
}
