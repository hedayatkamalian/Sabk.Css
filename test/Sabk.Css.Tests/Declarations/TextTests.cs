using Sabk.Css.Values.Constants.Texts.Aligns;

namespace Sabk.Css.Tests.Declarations;

public class TextTests
{
    [Theory]
    [InlineData(TextAlignValues.start, "text-align : start;")]
    [InlineData(TextAlignValues.end, "text-align : end;")]
    [InlineData(TextAlignValues.match_parent, "text-align : match-parent;")]
    public void TextAlign_New_Keywords_Should_Has_Correct_Output(TextAlignValues value, string expected)
    {
        AllDeclarations.TextAlign.SetValue(value).ToString().ShouldBe(expected);
    }
}
