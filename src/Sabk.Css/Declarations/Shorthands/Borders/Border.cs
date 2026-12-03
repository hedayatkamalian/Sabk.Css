using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Mixed;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands.Borders;

public class Border : ShortHandBase
{
    private SimpleValue? _styleValue;
    private WidthMixedValue? _widthValue;
    private ColorMixedValue? _colorValue;

    public Border() : base(CssProperties.border)
    {
    }

    protected Border(CssProperties cssProperties) : base(cssProperties) { }

    public Border SetValue(BorderStyleValues borderStyle)
    {
        ClearOverride();
        _styleValue = new SimpleValue(borderStyle.ToString(), true);
        return this;
    }

    public Border SetValue(BorderStyleValues borderStyle, WidthMixedValue borderWidth)
    {
        ClearOverride();
        _styleValue = new SimpleValue(borderStyle.ToString(), true);
        _widthValue = borderWidth;
        return this;
    }

    public ShortHandBase SetValue(BorderStyleValues borderStyle, ColorMixedValue color)
    {
        ClearOverride();
        _styleValue = new SimpleValue(borderStyle.ToString(), true);
        _colorValue = color;
        return this;
    }

    public ShortHandBase SetValue(BorderStyleValues borderStyle, WidthMixedValue borderWidth, ColorMixedValue color)
    {
        ClearOverride();
        _styleValue = new SimpleValue(borderStyle.ToString(), true);
        _widthValue = borderWidth;
        _colorValue = color;
        return this;
    }

    private void MakeStyle()
    {
        var values = new ValueBase?[] { _styleValue, _widthValue, _colorValue }.OfType<ValueBase>();
        Value = new SimpleValue(JoinValues(values));
    }

    public override string ToString()
    {
        if (OverrideValue == null)
        {
            MakeStyle();
        }

        return base.ToString();
    }
}
