using System.Globalization;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Tests.Values;

public class CultureInvariantTests
{
    public enum functionNames { fun_name };

    public static IEnumerable<object[]> Cultures => new[]
    {
        new object[] { "de-DE" },
        new object[] { "fa-IR" },
        new object[] { "fr-FR" },
        new object[] { "en-US" },
    };

    private static string Render(string cultureName, Func<string> render)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(cultureName);
            return render();
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void NumeralLengthValue_Should_Use_Dot_Decimal_Separator_In_Any_Culture(string culture)
    {
        Render(culture, () => new NumeralLengthValue(12.346, Sabk.Css.Base.Enums.LengthUnits.px).Value()).ShouldBe("12.35px");
        Render(culture, () => NumeralLengthValue.Point(-1.5).Value()).ShouldBe("-1.5pt");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void NumeralValue_Should_Use_Dot_Decimal_Separator_In_Any_Culture(string culture)
    {
        Render(culture, () => NumeralValue.Make(1.5).Value()).ShouldBe("1.5");
        Render(culture, () => NumeralValue.Make(-0.25).Value()).ShouldBe("-0.25");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void PercentValue_Should_Use_Dot_Decimal_Separator_In_Any_Culture(string culture)
    {
        Render(culture, () => PercentValue.Make(12.5f).Value()).ShouldBe("12.5%");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void FunctionValue_Should_Format_Numeric_Parameters_Invariantly(string culture)
    {
        Render(culture, () => new FunctionValue<functionNames>(functionNames.fun_name, 1, -2, 4.3, 0.5f, 1.25m).Value())
            .ShouldBe("fun_name(1, -2, 4.3, 0.5, 1.25)");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void NumeralPseudoClass_Should_Format_Argument_Invariantly(string culture)
    {
        Render(culture, () => new NumeralPseudoClass(NumeralPseudoClassTypes.nth_child, -2).Pseudo()).ShouldBe(":nth-child(-2)");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Declaration_Should_Render_Invariantly_In_Any_Culture(string culture)
    {
        Render(culture, () => AllDeclarations.Opacity.SetValue(NumeralValue.Make(0.75)).ToString()).ShouldBe("opacity : 0.75;");
    }
}
