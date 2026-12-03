using Sabk.Css.Base;
using Sabk.Css.Values.Mixed;

namespace Sabk.Css.Tests.Base;

public class MixedValueTests
{
    private class EmptyMixedValue : MixedValue
    {
    }

    [Fact]
    public void MixedValue_Without_Inner_Value_Should_Has_Empty_Output()
    {
        new EmptyMixedValue().Value().ShouldBe(string.Empty);
    }

    [Fact]
    public void MixedValue_With_Inner_Value_Should_Has_Correct_Output()
    {
        new WidthMixedValue(NumeralLengthValue.Pixel(10)).Value().ShouldBe("10px");
    }
}
