using System.Globalization;

namespace Sabk.Css.Tests.Values;

public class DimensionValueTests
{
    [Theory]
    [InlineData(LengthUnits.em, "1.5em")]
    [InlineData(LengthUnits.rem, "1.5rem")]
    [InlineData(LengthUnits.ch, "1.5ch")]
    [InlineData(LengthUnits.ex, "1.5ex")]
    [InlineData(LengthUnits.lh, "1.5lh")]
    [InlineData(LengthUnits.rlh, "1.5rlh")]
    [InlineData(LengthUnits.vmin, "1.5vmin")]
    [InlineData(LengthUnits.vmax, "1.5vmax")]
    [InlineData(LengthUnits.svw, "1.5svw")]
    [InlineData(LengthUnits.svh, "1.5svh")]
    [InlineData(LengthUnits.lvw, "1.5lvw")]
    [InlineData(LengthUnits.lvh, "1.5lvh")]
    [InlineData(LengthUnits.dvw, "1.5dvw")]
    [InlineData(LengthUnits.dvh, "1.5dvh")]
    [InlineData(LengthUnits.cqw, "1.5cqw")]
    [InlineData(LengthUnits.cqh, "1.5cqh")]
    [InlineData(LengthUnits.cqi, "1.5cqi")]
    [InlineData(LengthUnits.cqb, "1.5cqb")]
    [InlineData(LengthUnits.cqmin, "1.5cqmin")]
    [InlineData(LengthUnits.cqmax, "1.5cqmax")]
    [InlineData(LengthUnits.cm, "1.5cm")]
    [InlineData(LengthUnits.mm, "1.5mm")]
    [InlineData(LengthUnits.@in, "1.5in")]
    [InlineData(LengthUnits.pc, "1.5pc")]
    [InlineData(LengthUnits.Q, "1.5Q")]
    public void LengthUnits_Should_Has_Correct_Output(LengthUnits unit, string expected)
    {
        new NumeralLengthValue(1.5, unit).Value().ShouldBe(expected);
    }

    [Fact]
    public void Existing_LengthUnits_Should_Keep_Their_Values()
    {
        ((int)LengthUnits.px).ShouldBe(0);
        ((int)LengthUnits.pt).ShouldBe(1);
        ((int)LengthUnits.vw).ShouldBe(2);
        ((int)LengthUnits.vh).ShouldBe(3);
    }

    [Fact]
    public void Length_Factories_Should_Has_Correct_Output()
    {
        NumeralLengthValue.Em(1.25).Value().ShouldBe("1.25em");
        NumeralLengthValue.Rem(2).Value().ShouldBe("2rem");
        NumeralLengthValue.Ch(60).Value().ShouldBe("60ch");
        NumeralLengthValue.Vw(2.5).Value().ShouldBe("2.5vw");
        NumeralLengthValue.Vh(100).Value().ShouldBe("100vh");
        NumeralLengthValue.Vmin(33.3333).Value().ShouldBe("33.33vmin");
        NumeralLengthValue.Vmax(10).Value().ShouldBe("10vmax");
    }

    [Fact]
    public void DimensionValue_Should_Round_With_Invariant_Culture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            new DimensionValue<AngleUnits>(12.346, AngleUnits.deg).Value().ShouldBe("12.35deg");
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void AngleValue_Should_Has_Correct_Output()
    {
        AngleValue.Deg(45).Value().ShouldBe("45deg");
        AngleValue.Rad(1.57).Value().ShouldBe("1.57rad");
        AngleValue.Grad(100).Value().ShouldBe("100grad");
        AngleValue.Turn(0.5).Value().ShouldBe("0.5turn");
    }

    [Fact]
    public void AngleValue_Should_Work_As_Function_Parameter()
    {
        new FunctionValue<TransformFunctions>(TransformFunctions.rotate, AngleValue.Deg(90)).Value().ShouldBe("rotate(90deg)");
    }

    [Fact]
    public void TimeValue_Should_Has_Correct_Output()
    {
        TimeValue.Seconds(0.3).Value().ShouldBe("0.3s");
        TimeValue.Milliseconds(200).Value().ShouldBe("200ms");
    }

    [Fact]
    public void ResolutionValue_Should_Has_Correct_Output()
    {
        ResolutionValue.Dpi(96).Value().ShouldBe("96dpi");
        ResolutionValue.Dpcm(38).Value().ShouldBe("38dpcm");
        ResolutionValue.Dppx(2).Value().ShouldBe("2dppx");
        ResolutionValue.X(1.5).Value().ShouldBe("1.5x");
    }

    [Fact]
    public void FlexValue_Should_Has_Correct_Output()
    {
        FlexValue.Fr(1).Value().ShouldBe("1fr");
        FlexValue.Fr(0.555).Value().ShouldBe("0.56fr");
    }
}
