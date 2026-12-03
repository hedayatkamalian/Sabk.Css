namespace Sabk.Css.Tests.Values;

public class MathValueTests
{
    [Theory]
    [InlineData(MathOperators.add, "calc(100% + 2rem)")]
    [InlineData(MathOperators.subtract, "calc(100% - 2rem)")]
    [InlineData(MathOperators.multiply, "calc(100% * 2rem)")]
    [InlineData(MathOperators.divide, "calc(100% / 2rem)")]
    public void Calc_With_Operands_Should_Has_Correct_Output(MathOperators mathOperator, string expected)
    {
        MathValue.Calc(PercentValue.Make(100), mathOperator, NumeralLengthValue.Rem(2)).Value().ShouldBe(expected);
    }

    [Fact]
    public void Calc_With_Expression_Should_Has_Correct_Output()
    {
        MathValue.Calc("(100% - 10px) / 3").Value().ShouldBe("calc((100% - 10px) / 3)");
    }

    [Fact]
    public void Nested_Calc_Should_Has_Correct_Output()
    {
        var inner = MathValue.Calc(NumeralLengthValue.Pixel(10), MathOperators.add, NumeralLengthValue.Em(1));

        MathValue.Calc(inner, MathOperators.multiply, NumeralValue.Make(2)).Value().ShouldBe("calc(calc(10px + 1em) * 2)");
    }

    [Fact]
    public void Min_And_Max_Should_Has_Correct_Output()
    {
        MathValue.Min(NumeralLengthValue.Pixel(600), PercentValue.Make(90)).Value().ShouldBe("min(600px, 90%)");
        MathValue.Max(NumeralLengthValue.Rem(1)).Value().ShouldBe("max(1rem)");
    }

    [Fact]
    public void Clamp_Should_Has_Correct_Output()
    {
        MathValue.Clamp(NumeralLengthValue.Rem(1), NumeralLengthValue.Vw(2.5), NumeralLengthValue.Rem(2)).Value()
            .ShouldBe("clamp(1rem, 2.5vw, 2rem)");
    }

    [Fact]
    public void Min_And_Max_Without_Values_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => MathValue.Min());
        Should.Throw<ArgumentException>(() => MathValue.Max());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Calc_With_Empty_Expression_Should_Throw(string? expression)
    {
        Should.Throw<ArgumentException>(() => MathValue.Calc(expression!));
    }

    [Fact]
    public void Null_Operands_Should_Throw_ArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => MathValue.Calc(null!, MathOperators.add, NumeralLengthValue.Pixel(1)));
        Should.Throw<ArgumentNullException>(() => MathValue.Calc(NumeralLengthValue.Pixel(1), MathOperators.add, null!));
        Should.Throw<ArgumentNullException>(() => MathValue.Min(NumeralLengthValue.Pixel(1), null!));
        Should.Throw<ArgumentNullException>(() => MathValue.Max(null!, NumeralLengthValue.Pixel(1)));
        Should.Throw<ArgumentNullException>(() => MathValue.Clamp(null!, NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2))).ParamName.ShouldBe("min");
        Should.Throw<ArgumentNullException>(() => MathValue.Clamp(NumeralLengthValue.Pixel(1), null!, NumeralLengthValue.Pixel(2))).ParamName.ShouldBe("preferred");
        Should.Throw<ArgumentNullException>(() => MathValue.Clamp(NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2), null!)).ParamName.ShouldBe("max");
    }

    [Fact]
    public void Numeral_Declaration_Should_Accept_MathValue()
    {
        var width = AllDeclarations.Width.SetValue(MathValue.Calc(PercentValue.Make(100), MathOperators.subtract, NumeralLengthValue.Pixel(20)));

        width.ToString().ShouldBe("width : calc(100% - 20px);");
    }
}
