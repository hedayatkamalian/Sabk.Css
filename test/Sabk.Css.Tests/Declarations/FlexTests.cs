using Sabk.Css.Declarations.Definitions.Flexes;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Tests.Declarations;

public class FlexTests
{
    [Fact]
    public void JustifyContent_Should_Has_Correct_Output()
    {
        var justifyContent = new JustifyContent();
        justifyContent.SetValue(JustifyContentValues.space_between);

        justifyContent.ToString().ShouldBe("justify-content : space-between;");
    }

    [Fact]
    public void JustifyItems_Should_Has_Correct_Output()
    {
        var justifyItems = new JustifyItems();

        justifyItems.SetValue(JustifyItemsValues.flex_end);
        justifyItems.ToString().ShouldBe("justify-items : flex-end;");

        justifyItems.SetValue(JustifyItemsValues.first__baseline);
        justifyItems.ToString().ShouldBe("justify-items : first baseline;");
    }

    [Fact]
    public void AlignItems_Should_Has_Correct_Output()
    {
        var alignItems = new AlignItems();

        alignItems.SetValue(AlignItemsValues.flex_end);
        alignItems.ToString().ShouldBe("align-items : flex-end;");

        alignItems.SetValue(AlignItemsValues.first__baseline);
        alignItems.ToString().ShouldBe("align-items : first baseline;");
    }

    [Fact]
    public void FlexWrap_Should_Has_Correct_Output()
    {
        var flexWrap = new FlexWrap();

        flexWrap.SetValue(FlexWrapValues.wrap_reverse);
        flexWrap.ToString().ShouldBe("flex-wrap : wrap-reverse;");
    }

    [Fact]
    public void FlexDirection_Should_Has_Correct_Output()
    {
        var flexDirection = new FlexDirection();

        flexDirection.SetValue(FlexDirectionValues.row_reverse);
        flexDirection.ToString().ShouldBe("flex-direction : row-reverse;");
    }

    [Fact]
    public void AlignContent_Should_Has_Correct_Output()
    {
        var alignContent = new AlignContent();

        alignContent.SetValue(AlignContentValues.space_between);
        alignContent.ToString().ShouldBe("align-content : space-between;");

        alignContent.SetValue(AlignContentValues.first__baseline);
        alignContent.ToString().ShouldBe("align-content : first baseline;");

        alignContent.SetValue(AlignContentValues.safe__flex_end);
        alignContent.ToString().ShouldBe("align-content : safe flex-end;");

        alignContent.SetNormal();
        alignContent.ToString().ShouldBe("align-content : normal;");
    }

    [Fact]
    public void AlignSelf_Should_Has_Correct_Output()
    {
        var alignSelf = new AlignSelf();

        alignSelf.SetValue(AlignSelfValues.self_start);
        alignSelf.ToString().ShouldBe("align-self : self-start;");

        alignSelf.SetValue(AlignSelfValues.unsafe__self_end);
        alignSelf.ToString().ShouldBe("align-self : unsafe self-end;");

        alignSelf.SetValue(AlignSelfValues.anchor_center);
        alignSelf.ToString().ShouldBe("align-self : anchor-center;");

        alignSelf.SetNormal();
        alignSelf.ToString().ShouldBe("align-self : normal;");
    }

    [Fact]
    public void JustifySelf_Should_Has_Correct_Output()
    {
        var justifySelf = new JustifySelf();

        justifySelf.SetValue(JustifySelfValues.flex_start);
        justifySelf.ToString().ShouldBe("justify-self : flex-start;");

        justifySelf.SetValue(JustifySelfValues.last__baseline);
        justifySelf.ToString().ShouldBe("justify-self : last baseline;");

        justifySelf.SetValue(JustifySelfValues.safe__right);
        justifySelf.ToString().ShouldBe("justify-self : safe right;");

        justifySelf.SetNormal();
        justifySelf.ToString().ShouldBe("justify-self : normal;");
    }

    [Fact]
    public void RowGap_And_ColumnGap_Should_Has_Correct_Output()
    {
        var rowGap = new RowGap();
        rowGap.SetValue(NumeralLengthValue.Pixel(10));
        rowGap.ToString().ShouldBe("row-gap : 10px;");

        rowGap.SetNormal();
        rowGap.ToString().ShouldBe("row-gap : normal;");

        var columnGap = new ColumnGap();
        columnGap.SetValue(PercentValue.Make(5));
        columnGap.ToString().ShouldBe("column-gap : 5%;");

        columnGap.SetNormal();
        columnGap.ToString().ShouldBe("column-gap : normal;");
    }

    [Fact]
    public void FlexBasis_Should_Has_Correct_Output()
    {
        var flexBasis = new FlexBasis();

        flexBasis.SetValue(NumeralLengthValue.Pixel(200));
        flexBasis.ToString().ShouldBe("flex-basis : 200px;");

        flexBasis.SetValue(FlexBasisValues.max_content);
        flexBasis.ToString().ShouldBe("flex-basis : max-content;");

        flexBasis.SetValue(FlexBasisValues.fit_content);
        flexBasis.ToString().ShouldBe("flex-basis : fit-content;");

        flexBasis.SetValue(FlexBasisValues.auto);
        flexBasis.ToString().ShouldBe("flex-basis : auto;");
    }

    [Fact]
    public void FlexGrow_And_FlexShrink_Should_Has_Correct_Output()
    {
        var flexGrow = new FlexGrow();
        flexGrow.SetValue(NumeralValue.Make(1.5));
        flexGrow.ToString().ShouldBe("flex-grow : 1.5;");

        flexGrow.SetValue(MathValue.Calc("1 + 1"));
        flexGrow.ToString().ShouldBe("flex-grow : calc(1 + 1);");

        var flexShrink = new FlexShrink();
        flexShrink.SetValue(NumeralValue.Make(0));
        flexShrink.ToString().ShouldBe("flex-shrink : 0;");
    }

    [Fact]
    public void FlexGrow_Negative_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new FlexGrow().SetValue(NumeralValue.Make(-1)));
        Should.Throw<ArgumentOutOfRangeException>(() => new FlexShrink().SetValue(NumeralValue.Make(-1)));
    }

    [Fact]
    public void Order_Should_Has_Correct_Output()
    {
        var order = new Order();

        order.SetValue(-2);
        order.ToString().ShouldBe("order : -2;");

        order.SetValue(3).SetImportant();
        order.ToString().ShouldBe("order : 3 !important;");
    }

    [Theory]
    [InlineData(AlignContentValues.flex_start, "flex-start")]
    [InlineData(AlignContentValues.flex_end, "flex-end")]
    [InlineData(AlignContentValues.space_between, "space-between")]
    [InlineData(AlignContentValues.space_around, "space-around")]
    [InlineData(AlignContentValues.space_evenly, "space-evenly")]
    [InlineData(AlignContentValues.first__baseline, "first baseline")]
    [InlineData(AlignContentValues.last__baseline, "last baseline")]
    [InlineData(AlignContentValues.safe__center, "safe center")]
    [InlineData(AlignContentValues.unsafe__center, "unsafe center")]
    [InlineData(AlignContentValues.safe__start, "safe start")]
    [InlineData(AlignContentValues.unsafe__start, "unsafe start")]
    [InlineData(AlignContentValues.safe__end, "safe end")]
    [InlineData(AlignContentValues.unsafe__end, "unsafe end")]
    [InlineData(AlignContentValues.safe__flex_start, "safe flex-start")]
    [InlineData(AlignContentValues.unsafe__flex_start, "unsafe flex-start")]
    [InlineData(AlignContentValues.safe__flex_end, "safe flex-end")]
    [InlineData(AlignContentValues.unsafe__flex_end, "unsafe flex-end")]
    public void AlignContent_Keywords_Should_Has_Correct_Output(AlignContentValues value, string expected)
    {
        new AlignContent().SetValue(value).ToString().ShouldBe($"align-content : {expected};");
    }

    [Theory]
    [InlineData(AlignSelfValues.self_start, "self-start")]
    [InlineData(AlignSelfValues.self_end, "self-end")]
    [InlineData(AlignSelfValues.flex_start, "flex-start")]
    [InlineData(AlignSelfValues.flex_end, "flex-end")]
    [InlineData(AlignSelfValues.first__baseline, "first baseline")]
    [InlineData(AlignSelfValues.last__baseline, "last baseline")]
    [InlineData(AlignSelfValues.anchor_center, "anchor-center")]
    [InlineData(AlignSelfValues.safe__center, "safe center")]
    [InlineData(AlignSelfValues.unsafe__center, "unsafe center")]
    [InlineData(AlignSelfValues.safe__start, "safe start")]
    [InlineData(AlignSelfValues.unsafe__start, "unsafe start")]
    [InlineData(AlignSelfValues.safe__end, "safe end")]
    [InlineData(AlignSelfValues.unsafe__end, "unsafe end")]
    [InlineData(AlignSelfValues.safe__self_start, "safe self-start")]
    [InlineData(AlignSelfValues.unsafe__self_start, "unsafe self-start")]
    [InlineData(AlignSelfValues.safe__self_end, "safe self-end")]
    [InlineData(AlignSelfValues.unsafe__self_end, "unsafe self-end")]
    [InlineData(AlignSelfValues.safe__flex_start, "safe flex-start")]
    [InlineData(AlignSelfValues.unsafe__flex_start, "unsafe flex-start")]
    [InlineData(AlignSelfValues.safe__flex_end, "safe flex-end")]
    [InlineData(AlignSelfValues.unsafe__flex_end, "unsafe flex-end")]
    public void AlignSelf_Keywords_Should_Has_Correct_Output(AlignSelfValues value, string expected)
    {
        new AlignSelf().SetValue(value).ToString().ShouldBe($"align-self : {expected};");
    }

    [Theory]
    [InlineData(JustifySelfValues.self_start, "self-start")]
    [InlineData(JustifySelfValues.self_end, "self-end")]
    [InlineData(JustifySelfValues.flex_start, "flex-start")]
    [InlineData(JustifySelfValues.flex_end, "flex-end")]
    [InlineData(JustifySelfValues.first__baseline, "first baseline")]
    [InlineData(JustifySelfValues.last__baseline, "last baseline")]
    [InlineData(JustifySelfValues.anchor_center, "anchor-center")]
    [InlineData(JustifySelfValues.safe__center, "safe center")]
    [InlineData(JustifySelfValues.unsafe__center, "unsafe center")]
    [InlineData(JustifySelfValues.safe__start, "safe start")]
    [InlineData(JustifySelfValues.unsafe__start, "unsafe start")]
    [InlineData(JustifySelfValues.safe__end, "safe end")]
    [InlineData(JustifySelfValues.unsafe__end, "unsafe end")]
    [InlineData(JustifySelfValues.safe__self_start, "safe self-start")]
    [InlineData(JustifySelfValues.unsafe__self_start, "unsafe self-start")]
    [InlineData(JustifySelfValues.safe__self_end, "safe self-end")]
    [InlineData(JustifySelfValues.unsafe__self_end, "unsafe self-end")]
    [InlineData(JustifySelfValues.safe__flex_start, "safe flex-start")]
    [InlineData(JustifySelfValues.unsafe__flex_start, "unsafe flex-start")]
    [InlineData(JustifySelfValues.safe__flex_end, "safe flex-end")]
    [InlineData(JustifySelfValues.unsafe__flex_end, "unsafe flex-end")]
    [InlineData(JustifySelfValues.safe__left, "safe left")]
    [InlineData(JustifySelfValues.unsafe__left, "unsafe left")]
    [InlineData(JustifySelfValues.safe__right, "safe right")]
    [InlineData(JustifySelfValues.unsafe__right, "unsafe right")]
    public void JustifySelf_Keywords_Should_Has_Correct_Output(JustifySelfValues value, string expected)
    {
        new JustifySelf().SetValue(value).ToString().ShouldBe($"justify-self : {expected};");
    }

    [Theory]
    [InlineData(FlexBasisValues.max_content, "max-content")]
    [InlineData(FlexBasisValues.min_content, "min-content")]
    [InlineData(FlexBasisValues.fit_content, "fit-content")]
    public void FlexBasis_Keywords_Should_Has_Correct_Output(FlexBasisValues value, string expected)
    {
        new FlexBasis().SetValue(value).ToString().ShouldBe($"flex-basis : {expected};");
    }

    [Fact]
    public void FlexShrink_And_Order_MathValue_Should_Has_Correct_Output()
    {
        new FlexShrink().SetValue(MathValue.Calc("2 / 2")).ToString().ShouldBe("flex-shrink : calc(2 / 2);");
        new Order().SetValue(MathValue.Calc("1 + 2")).ToString().ShouldBe("order : calc(1 + 2);");
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void FlexGrow_NonFinite_Should_Throw(double value)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new FlexGrow().SetValue(NumeralValue.Make(value)));
        Should.Throw<ArgumentOutOfRangeException>(() => new FlexShrink().SetValue(NumeralValue.Make(value)));
    }
}
