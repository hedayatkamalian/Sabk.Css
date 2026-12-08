using Sabk.Css.Declarations.Definitions.Interaction;
using Sabk.Css.Values.Constants.Interaction;

namespace Sabk.Css.Tests.Declarations;

public class InteractionTests
{
    [Fact]
    public void Cursor_Should_Has_Correct_Output()
    {
        var cursor = new Cursor();

        cursor.SetValue(CursorValues.pointer);
        cursor.ToString().ShouldBe("cursor : pointer;");

        cursor.SetValue(CursorValues.@default);
        cursor.ToString().ShouldBe("cursor : default;");

        cursor.SetValue(CursorValues.not_allowed);
        cursor.ToString().ShouldBe("cursor : not-allowed;");

        cursor.SetValue(CursorValues.nwse_resize);
        cursor.ToString().ShouldBe("cursor : nwse-resize;");
    }

    [Theory]
    [InlineData(CursorValues.context_menu, "context-menu")]
    [InlineData(CursorValues.vertical_text, "vertical-text")]
    [InlineData(CursorValues.no_drop, "no-drop")]
    [InlineData(CursorValues.not_allowed, "not-allowed")]
    [InlineData(CursorValues.all_scroll, "all-scroll")]
    [InlineData(CursorValues.col_resize, "col-resize")]
    [InlineData(CursorValues.row_resize, "row-resize")]
    [InlineData(CursorValues.n_resize, "n-resize")]
    [InlineData(CursorValues.e_resize, "e-resize")]
    [InlineData(CursorValues.s_resize, "s-resize")]
    [InlineData(CursorValues.w_resize, "w-resize")]
    [InlineData(CursorValues.ne_resize, "ne-resize")]
    [InlineData(CursorValues.nw_resize, "nw-resize")]
    [InlineData(CursorValues.se_resize, "se-resize")]
    [InlineData(CursorValues.sw_resize, "sw-resize")]
    [InlineData(CursorValues.ew_resize, "ew-resize")]
    [InlineData(CursorValues.ns_resize, "ns-resize")]
    [InlineData(CursorValues.nesw_resize, "nesw-resize")]
    [InlineData(CursorValues.nwse_resize, "nwse-resize")]
    [InlineData(CursorValues.zoom_in, "zoom-in")]
    [InlineData(CursorValues.zoom_out, "zoom-out")]
    public void Cursor_Keywords_Should_Has_Correct_Output(CursorValues value, string expected)
    {
        new Cursor().SetValue(value).ToString().ShouldBe($"cursor : {expected};");
    }
}
