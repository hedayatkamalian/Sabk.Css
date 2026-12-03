using Sabk.Css.Base;

namespace Sabk.Css.Tests.Values;

public class ValueListTests
{
    [Fact]
    public void Comma_List_Should_Has_Correct_Output()
    {
        ValueList.Comma(TimeValue.Seconds(1), TimeValue.Milliseconds(200)).Value().ShouldBe("1s, 200ms");
    }

    [Fact]
    public void Space_List_Should_Skip_Empty_Values()
    {
        ValueList.Space(NumeralLengthValue.Pixel(1), new SimpleValue(""), NumeralLengthValue.Pixel(2)).Value().ShouldBe("1px 2px");
    }

    [Fact]
    public void List_Should_Skip_Null_Values()
    {
        ValueList.Comma(new ValueBase[] { NumeralLengthValue.Pixel(1), null!, NumeralLengthValue.Pixel(2) }).Value().ShouldBe("1px, 2px");
    }

    [Fact]
    public void List_From_Enumerable_Should_Has_Correct_Output()
    {
        var values = new List<ValueBase> { NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2) };

        ValueList.Space(values).Value().ShouldBe("1px 2px");
        ValueList.Comma(values).Value().ShouldBe("1px, 2px");
    }

    [Fact]
    public void Nested_Lists_Should_Has_Correct_Output()
    {
        var list = ValueList.Comma(
            ValueList.Space(NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2)),
            ValueList.Space(NumeralLengthValue.Pixel(3), NumeralLengthValue.Pixel(4)));

        list.Value().ShouldBe("1px 2px, 3px 4px");
    }

    [Fact]
    public void Empty_List_Should_Has_Empty_Output()
    {
        ValueList.Comma().Value().ShouldBe(string.Empty);
    }
}
